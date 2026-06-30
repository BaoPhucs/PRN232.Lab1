namespace PRN232.Lab3.CourseService.Repositories.Entity
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }

        // No navigation property to Student: Student lives in Student Service's own
        // database. Cross-service student data is fetched via the gRPC client instead.
        public int StudentId { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public DateTime EnrollDate { get; set; }
        public string Status { get; set; } = "";
    }
}
