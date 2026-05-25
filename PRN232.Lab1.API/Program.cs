using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PRN232.Lab1.API.Middleware;
using PRN232.Lab1.Repositories;
using PRN232.Lab1.Repositories.Interfaces;
using PRN232.Lab1.Repositories.Repositories;
using PRN232.Lab1.Services.Interfaces;
using PRN232.Lab1.Services.Services;
using System.IO;
using System.Reflection;

namespace PRN232.Lab1.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<Lab1DbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Dependency Injection - Repositories
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<ICourseRepository, CourseRepository>();
            builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
            builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
            builder.Services.AddScoped<ISemesterRepository, SemesterRepository>();

            // Dependency Injection - Services
            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddScoped<ICourseService, CourseService>();
            builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
            builder.Services.AddScoped<ISubjectService, SubjectService>();
            builder.Services.AddScoped<ISemesterService, SemesterService>();

            builder.Services.AddRouting(options => options.LowercaseUrls = true);
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "PRN232 Lab1 - LMS API",
                    Version = "v1",
                    Description = "Learning Management System REST API — PRN232 Lab 1. Supports search, sort, paging, field selection, and resource expansion."
                });

                // Include XML comments for Swagger documentation
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                    options.IncludeXmlComments(xmlPath);
            });

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<Lab1DbContext>();
                db.Database.EnsureCreated();

                // Reset PostgreSQL sequences after seeding so new inserts get correct auto-increment IDs
                try
                {
                    var tables = new[]
                    {
                        ("Students",   "StudentId"),
                        ("Courses",    "CourseId"),
                        ("Subjects",   "SubjectId"),
                        ("Semesters",  "SemesterId"),
                        ("Enrollments","EnrollmentId")
                    };
                    foreach (var (table, col) in tables)
                    {
                        db.Database.ExecuteSqlRaw(
                            $"SELECT setval(pg_get_serial_sequence('\"{table}\"', '{col}'), " +
                            $"COALESCE((SELECT MAX(\"{col}\") FROM \"{table}\"), 0) + 1, false)");
                    }
                }
                catch
                {
                    // Sequence reset is best-effort; does not affect read operations
                }
            }

            // Global exception handler — catches unhandled exceptions from all controllers
            app.UseMiddleware<ExceptionMiddleware>();

            // Enable Swagger in all environments (required for Docker demo)
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "PRN232 Lab1 API v1");
                options.RoutePrefix = "swagger";
            });

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
