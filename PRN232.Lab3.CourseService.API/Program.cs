using Asp.Versioning;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PRN232.Lab3.Common.Middleware;
using PRN232.Lab3.Common.Telemetry;
using PRN232.Lab3.CourseService.API.Resilience;
using PRN232.Lab3.CourseService.Repositories;
using PRN232.Lab3.CourseService.Repositories.Interfaces;
using PRN232.Lab3.CourseService.Repositories.Repositories;
using PRN232.Lab3.CourseService.Services.Grpc;
using PRN232.Lab3.CourseService.Services.Interfaces;
using PRN232.Lab3.CourseService.Services.Messaging;
using PRN232.Lab3.Protos;
using OpenTelemetry.Trace;
using Serilog;
using System.IO;
using System.Reflection;
using System.Text;

namespace PRN232.Lab3.CourseService.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Allow the gRPC client to call Student Service over plaintext HTTP/2 (h2c) inside the
            // Docker network — no TLS between services in this lab setup.
            AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

            var builder = WebApplication.CreateBuilder(args);

            // Serilog
            builder.Host.UseSerilog((ctx, cfg) => cfg
                .ReadFrom.Configuration(ctx.Configuration)
                .WriteTo.Console()
                .Enrich.FromLogContext());

            // OpenTelemetry distributed tracing, exported to Jaeger — also traces the outgoing
            // gRPC call to Student Service so the Gateway -> Course -> Student hop is one trace.
            builder.Services.AddLab3OpenTelemetry("course-service", builder.Configuration,
                tracing => tracing.AddGrpcClientInstrumentation());

            // Database
            builder.Services.AddDbContext<CourseDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Redis-backed distributed cache for gRPC student lookups (see StudentGrpcClient)
            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = builder.Configuration.GetConnectionString("Redis");
                options.InstanceName = "course-service:";
            });

            // Dependency Injection - Repositories
            builder.Services.AddScoped<ICourseRepository, CourseRepository>();
            builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
            builder.Services.AddScoped<ISemesterRepository, SemesterRepository>();
            builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();

            // Dependency Injection - Services
            builder.Services.AddScoped<ICourseService, Services.Services.CourseService>();
            builder.Services.AddScoped<ISubjectService, Services.Services.SubjectService>();
            builder.Services.AddScoped<ISemesterService, Services.Services.SemesterService>();
            builder.Services.AddScoped<IEnrollmentService, Services.Services.EnrollmentService>();

            // RabbitMQ publisher — Course Service publishes "enrollment.created" after a
            // successful enrollment; the connection is shared for the app's lifetime.
            builder.Services.AddSingleton<IEventPublisher, RabbitMqEventPublisher>();

            // gRPC client to Student Service. Retry + circuit breaker are applied around the
            // individual gRPC calls (see StudentGrpcClient) rather than via AddPolicyHandler,
            // since Grpc.Net.Client's connection balancer fails below the HttpClient handler
            // pipeline that AddPolicyHandler wraps.
            builder.Services.AddGrpcClient<StudentGrpcService.StudentGrpcServiceClient>(options =>
            {
                options.Address = new Uri(builder.Configuration["StudentService:GrpcUrl"]!);
            });
            builder.Services.AddSingleton(GrpcResiliencePolicies.BuildStudentServicePolicy());
            builder.Services.AddScoped<IStudentGrpcClient, StudentGrpcClient>();

            // FluentValidation
            builder.Services.AddFluentValidationAutoValidation();

            // JWT Authentication
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                    };
                });
            builder.Services.AddAuthorization();

            // API Versioning
            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            }).AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

            builder.Services.AddRouting(options => options.LowercaseUrls = true);

            // Content Negotiation (JSON + XML)
            builder.Services.AddControllers(options =>
            {
                options.RespectBrowserAcceptHeader = true;
                options.ReturnHttpNotAcceptable = true;
            }).AddXmlSerializerFormatters();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "PRN232 Lab3 - Course Service",
                    Version = "v1",
                    Description = "Course microservice — courses, subjects, semesters, enrollments. Calls Student Service via gRPC to verify student existence."
                });
                options.SwaggerDoc("v2", new OpenApiInfo
                {
                    Title = "PRN232 Lab3 - Course Service",
                    Version = "v2",
                    Description = "Course microservice v2."
                });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter JWT token"
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        Array.Empty<string>()
                    }
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                    options.IncludeXmlComments(xmlPath);
            });

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<CourseDbContext>();
                db.Database.EnsureCreated();

                try
                {
                    var tables = new[]
                    {
                        ("Courses", "CourseId"),
                        ("Subjects", "SubjectId"),
                        ("Semesters", "SemesterId"),
                        ("Enrollments", "EnrollmentId")
                    };
                    foreach (var (table, col) in tables)
                    {
                        db.Database.ExecuteSqlRaw(
                            $"SELECT setval(pg_get_serial_sequence('\"{table}\"', '{col}'), " +
                            $"COALESCE((SELECT MAX(\"{col}\") FROM \"{table}\"), 0) + 1, false)");
                    }
                }
                catch { }
            }

            app.UseSerilogRequestLogging();
            app.UseMiddleware<ExceptionMiddleware>();

            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Course Service API v1");
                options.SwaggerEndpoint("/swagger/v2/swagger.json", "Course Service API v2");
                options.RoutePrefix = "swagger";
            });

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
