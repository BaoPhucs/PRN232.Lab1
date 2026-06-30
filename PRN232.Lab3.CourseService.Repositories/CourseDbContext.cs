using Microsoft.EntityFrameworkCore;
using PRN232.Lab3.CourseService.Repositories.Entity;

namespace PRN232.Lab3.CourseService.Repositories
{
    public class CourseDbContext : DbContext
    {
        public CourseDbContext(DbContextOptions<CourseDbContext> options) : base(options) { }

        public DbSet<Semester> Semesters { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Seed Học kỳ (8 Học kỳ thực tế theo dữ liệu hệ thống)
            var semesters = new List<Semester>
            {
                new Semester { SemesterId = 1, SemesterName = "Summer2026", StartDate = new DateTime(2026, 5, 11).ToUniversalTime(), EndDate = new DateTime(2026, 9, 6).ToUniversalTime() },
                new Semester { SemesterId = 2, SemesterName = "Spring2026", StartDate = new DateTime(2026, 1, 5).ToUniversalTime(), EndDate = new DateTime(2026, 5, 10).ToUniversalTime() },
                new Semester { SemesterId = 3, SemesterName = "Fall2025", StartDate = new DateTime(2025, 9, 8).ToUniversalTime(), EndDate = new DateTime(2025, 12, 28).ToUniversalTime() },
                new Semester { SemesterId = 4, SemesterName = "Summer2025", StartDate = new DateTime(2025, 5, 12).ToUniversalTime(), EndDate = new DateTime(2025, 9, 6).ToUniversalTime() },
                new Semester { SemesterId = 5, SemesterName = "Spring2025", StartDate = new DateTime(2025, 1, 6).ToUniversalTime(), EndDate = new DateTime(2025, 5, 11).ToUniversalTime() },
                new Semester { SemesterId = 6, SemesterName = "Fall2024", StartDate = new DateTime(2024, 9, 2).ToUniversalTime(), EndDate = new DateTime(2024, 12, 31).ToUniversalTime() },
                new Semester { SemesterId = 7, SemesterName = "Summer2024", StartDate = new DateTime(2024, 5, 6).ToUniversalTime(), EndDate = new DateTime(2024, 8, 31).ToUniversalTime() },
                new Semester { SemesterId = 8, SemesterName = "Spring2024", StartDate = new DateTime(2024, 1, 2).ToUniversalTime(), EndDate = new DateTime(2024, 5, 5).ToUniversalTime() }
            };
            modelBuilder.Entity<Semester>().HasData(semesters);

            // 2. Seed Danh mục môn học thực tế
            var subjects = new List<Subject>
            {
                new Subject { SubjectId = 1, SubjectCode = "PRF192", SubjectName = "Programming Fundamentals", Credit = 3 },
                new Subject { SubjectId = 2, SubjectCode = "MAE101", SubjectName = "Mathematics for Engineering", Credit = 3 },
                new Subject { SubjectId = 3, SubjectCode = "CEA201", SubjectName = "Computer Organization and Architecture", Credit = 3 },
                new Subject { SubjectId = 4, SubjectCode = "CSI104", SubjectName = "Introduction to computing", Credit = 3 },
                new Subject { SubjectId = 5, SubjectCode = "SSL101c", SubjectName = "Academic Skills for University Success", Credit = 3 },
                new Subject { SubjectId = 6, SubjectCode = "NWC204", SubjectName = "Computer Networking", Credit = 3 },
                new Subject { SubjectId = 7, SubjectCode = "SSG104", SubjectName = "Communication and In-Group Working Skills", Credit = 3 },
                new Subject { SubjectId = 8, SubjectCode = "PRO192", SubjectName = "Object-Oriented Programming", Credit = 3 },
                new Subject { SubjectId = 9, SubjectCode = "MAD101", SubjectName = "Discrete mathematics", Credit = 3 },
                new Subject { SubjectId = 10, SubjectCode = "OSG202", SubjectName = "Operating Systems", Credit = 3 },
                new Subject { SubjectId = 11, SubjectCode = "DBI202", SubjectName = "Database Systems", Credit = 3 },
                new Subject { SubjectId = 12, SubjectCode = "CSD201", SubjectName = "Data Structures and Algorithms", Credit = 3 },
                new Subject { SubjectId = 13, SubjectCode = "LAB211", SubjectName = "OOP with Java Lab", Credit = 3 },
                new Subject { SubjectId = 14, SubjectCode = "WED201c", SubjectName = "Web Design", Credit = 3 },
                new Subject { SubjectId = 15, SubjectCode = "JPD123", SubjectName = "Elementary Japanese 1-A1.2", Credit = 3 },
                new Subject { SubjectId = 16, SubjectCode = "MAS291", SubjectName = "Statistics & Probability", Credit = 3 },
                new Subject { SubjectId = 17, SubjectCode = "PRJ301", SubjectName = "Java Web application development", Credit = 3 },
                new Subject { SubjectId = 18, SubjectCode = "SWE201c", SubjectName = "Introduction to Software Engineering", Credit = 3 },
                new Subject { SubjectId = 19, SubjectCode = "IoT102t", SubjectName = "Internet of Things", Credit = 3 },
                new Subject { SubjectId = 20, SubjectCode = "ITE302c", SubjectName = "Ethics in IT", Credit = 3 },
                new Subject { SubjectId = 21, SubjectCode = "WDU203c", SubjectName = "The UI/UX Design", Credit = 3 },
                new Subject { SubjectId = 22, SubjectCode = "PRN212", SubjectName = "Basic Cross-Platform Application Programming With .NET", Credit = 3 },
                new Subject { SubjectId = 23, SubjectCode = "SWR302", SubjectName = "Software Requirements", Credit = 3 },
                new Subject { SubjectId = 24, SubjectCode = "SWT301", SubjectName = "Software Testing", Credit = 3 },
                new Subject { SubjectId = 25, SubjectCode = "SWP391", SubjectName = "Software development project", Credit = 3 },
                new Subject { SubjectId = 26, SubjectCode = "OJT202", SubjectName = "On the job training", Credit = 10 },
                new Subject { SubjectId = 27, SubjectCode = "ENW493c", SubjectName = "Research Methods & Academic Writing Skills", Credit = 3 },
                new Subject { SubjectId = 28, SubjectCode = "PRN222", SubjectName = "Advanced Cross-Platform Application Programming With .NET", Credit = 3 },
                new Subject { SubjectId = 29, SubjectCode = "EXE101", SubjectName = "Experiential Entrepreneurship 1", Credit = 3 },
                new Subject { SubjectId = 30, SubjectCode = "PRU213", SubjectName = "Game Programming with C#", Credit = 3 },
                new Subject { SubjectId = 31, SubjectCode = "PMG201c", SubjectName = "Project Management", Credit = 3 },
                new Subject { SubjectId = 32, SubjectCode = "SWD392", SubjectName = "Software Architecture and Design", Credit = 3 },
                new Subject { SubjectId = 33, SubjectCode = "MLN111", SubjectName = "Philosophy of Marxism – Leninism", Credit = 3 },
                new Subject { SubjectId = 34, SubjectCode = "MLN122", SubjectName = "Political economics of Marxism – Leninism", Credit = 3 },
                new Subject { SubjectId = 35, SubjectCode = "PRM393", SubjectName = "Mobile Programming", Credit = 3 },
                new Subject { SubjectId = 36, SubjectCode = "EXE201", SubjectName = "Experiential Entrepreneurship 2", Credit = 3 },
                new Subject { SubjectId = 37, SubjectCode = "PRN232", SubjectName = "Building Cross-Platform Back-End Application With .NET", Credit = 3 }
            };
            modelBuilder.Entity<Subject>().HasData(subjects);

            // 3. Seed Courses (Mở lớp học theo từng học kỳ tương ứng)
            var courses = new List<Course>
            {
                // Spring2024 (Kỳ 8)
                new Course { CourseId = 1, CourseName = "PRF192_Spring2024", SemesterId = 8 },
                new Course { CourseId = 2, CourseName = "MAE101_Spring2024", SemesterId = 8 },
                new Course { CourseId = 3, CourseName = "CEA201_Spring2024", SemesterId = 8 },
                new Course { CourseId = 4, CourseName = "CSI104_Spring2024", SemesterId = 8 },
                new Course { CourseId = 5, CourseName = "SSL101c_Spring2024", SemesterId = 8 },
                // Summer2024 (Kỳ 7)
                new Course { CourseId = 6, CourseName = "NWC204_Summer2024", SemesterId = 7 },
                new Course { CourseId = 7, CourseName = "SSG104_Summer2024", SemesterId = 7 },
                new Course { CourseId = 8, CourseName = "PRO192_Summer2024", SemesterId = 7 },
                new Course { CourseId = 9, CourseName = "MAD101_Summer2024", SemesterId = 7 },
                new Course { CourseId = 10, CourseName = "OSG202_Summer2024", SemesterId = 7 },
                new Course { CourseId = 11, CourseName = "DBI202_Summer2024", SemesterId = 7 },
                // Fall2024 (Kỳ 6)
                new Course { CourseId = 12, CourseName = "CSD201_Fall2024", SemesterId = 6 },
                new Course { CourseId = 13, CourseName = "LAB211_Fall2024", SemesterId = 6 },
                new Course { CourseId = 14, CourseName = "WED201c_Fall2024", SemesterId = 6 },
                new Course { CourseId = 15, CourseName = "JPD123_Fall2024", SemesterId = 6 },
                new Course { CourseId = 16, CourseName = "MAS291_Fall2024", SemesterId = 6 },
                // Spring2025 (Kỳ 5)
                new Course { CourseId = 17, CourseName = "PRJ301_Spring2025", SemesterId = 5 },
                new Course { CourseId = 18, CourseName = "SWE201c_Spring2025", SemesterId = 5 },
                new Course { CourseId = 19, CourseName = "IoT102t_Spring2025", SemesterId = 5 },
                new Course { CourseId = 20, CourseName = "ITE302c_Spring2025", SemesterId = 5 },
                // Summer2025 (Kỳ 4)
                new Course { CourseId = 21, CourseName = "WDU203c_Summer2025", SemesterId = 4 },
                new Course { CourseId = 22, CourseName = "PRN212_Summer2025", SemesterId = 4 },
                new Course { CourseId = 23, CourseName = "SWR302_Summer2025", SemesterId = 4 },
                new Course { CourseId = 24, CourseName = "SWT301_Summer2025", SemesterId = 4 },
                new Course { CourseId = 25, CourseName = "SWP391_Summer2025", SemesterId = 4 },
                // Fall2025 (Kỳ 3)
                new Course { CourseId = 26, CourseName = "OJT202_Fall2025", SemesterId = 3 },
                new Course { CourseId = 27, CourseName = "ENW493c_Fall2025", SemesterId = 3 },
                // Spring2026 (Kỳ 2)
                new Course { CourseId = 28, CourseName = "PRN222_Spring2026", SemesterId = 2 },
                new Course { CourseId = 29, CourseName = "EXE101_Spring2026", SemesterId = 2 },
                new Course { CourseId = 30, CourseName = "PRU213_Spring2026", SemesterId = 2 },
                new Course { CourseId = 31, CourseName = "PMG201c_Spring2026", SemesterId = 2 },
                new Course { CourseId = 32, CourseName = "SWD392_Spring2026", SemesterId = 2 },
                new Course { CourseId = 33, CourseName = "MLN111_Spring2026", SemesterId = 2 },
                // Summer2026 - Kỳ hiện tại (Kỳ 1)
                new Course { CourseId = 34, CourseName = "MLN122_Summer2026", SemesterId = 1 },
                new Course { CourseId = 35, CourseName = "PRM393_Summer2026", SemesterId = 1 },
                new Course { CourseId = 36, CourseName = "EXE201_Summer2026", SemesterId = 1 },
                new Course { CourseId = 37, CourseName = "PRN232_Summer2026", SemesterId = 1 }
            };
            modelBuilder.Entity<Course>().HasData(courses);

            // 4. Seed Enrollments (StudentId 1..50 — must match Student Service's seeded IDs,
            // since there's no cross-database FK between the two services).
            var enrollments = new List<Enrollment>();
            int enrollId = 1;

            for (int studentId = 1; studentId <= 50; studentId++)
            {
                for (int courseIdx = 0; courseIdx < courses.Count; courseIdx++)
                {
                    var c = courses[courseIdx];
                    string status = c.SemesterId == 1 ? "Studying" : "Passed"; // Học kỳ 1 (Summer2026) là Studying

                    enrollments.Add(new Enrollment
                    {
                        EnrollmentId = enrollId++,
                        StudentId = studentId,
                        CourseId = c.CourseId,
                        EnrollDate = new DateTime(2024, 1, 1).AddDays(courseIdx * 20).ToUniversalTime(),
                        Status = status
                    });
                }
            }
            modelBuilder.Entity<Enrollment>().HasData(enrollments);
        }
    }
}
