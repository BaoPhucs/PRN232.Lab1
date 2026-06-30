using Asp.Versioning;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PRN232.Lab3.Common.Middleware;
using PRN232.Lab3.Common.Telemetry;
using PRN232.Lab3.StudentService.API.Grpc;
using PRN232.Lab3.StudentService.API.Messaging;
using PRN232.Lab3.StudentService.API.Validators;
using PRN232.Lab3.StudentService.Repositories;
using PRN232.Lab3.StudentService.Repositories.Interfaces;
using PRN232.Lab3.StudentService.Repositories.Repositories;
using PRN232.Lab3.StudentService.Services.Interfaces;
using Serilog;
using System.IO;
using System.Reflection;
using System.Text;

namespace PRN232.Lab3.StudentService.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Serilog
            builder.Host.UseSerilog((ctx, cfg) => cfg
                .ReadFrom.Configuration(ctx.Configuration)
                .WriteTo.Console()
                .Enrich.FromLogContext());

            // Kestrel: separate ports for REST (HTTP/1.1, port 8080) and gRPC (HTTP/2 cleartext,
            // port 8081). Mixing both protocols on one port without TLS is unreliable in Kestrel
            // (ALPN-based negotiation needs TLS), so Course Service's gRPC client targets 8081.
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.ListenAnyIP(8080, o => o.Protocols = HttpProtocols.Http1);
                options.ListenAnyIP(8081, o => o.Protocols = HttpProtocols.Http2);
            });

            // OpenTelemetry distributed tracing, exported to Jaeger
            builder.Services.AddLab3OpenTelemetry("student-service", builder.Configuration);

            // Database
            builder.Services.AddDbContext<StudentDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Dependency Injection
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<IStudentService, Services.Services.StudentService>();

            // RabbitMQ consumer — listens for Course Service's "enrollment.created" event.
            builder.Services.AddHostedService<EnrollmentCreatedConsumer>();

            // gRPC server
            builder.Services.AddGrpc();

            // FluentValidation
            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssemblyContaining<CreateStudentValidator>();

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
                    Title = "PRN232 Lab3 - Student Service",
                    Version = "v1",
                    Description = "Student microservice — student management. Also exposes a gRPC server consumed by Course Service."
                });
                options.SwaggerDoc("v2", new OpenApiInfo
                {
                    Title = "PRN232 Lab3 - Student Service",
                    Version = "v2",
                    Description = "Student microservice v2."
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
                var db = scope.ServiceProvider.GetRequiredService<StudentDbContext>();
                db.Database.EnsureCreated();

                try
                {
                    db.Database.ExecuteSqlRaw(
                        "SELECT setval(pg_get_serial_sequence('\"Students\"', 'StudentId'), " +
                        "COALESCE((SELECT MAX(\"StudentId\") FROM \"Students\"), 0) + 1, false)");
                }
                catch { }
            }

            app.UseSerilogRequestLogging();
            app.UseMiddleware<ExceptionMiddleware>();

            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Student Service API v1");
                options.SwaggerEndpoint("/swagger/v2/swagger.json", "Student Service API v2");
                options.RoutePrefix = "swagger";
            });

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.MapGrpcService<StudentGrpcServiceImpl>();
            app.Run();
        }
    }
}
