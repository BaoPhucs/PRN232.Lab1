namespace PRN232.Lab3.CourseService.Repositories.Entity
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
        public int SemesterId { get; set; }
        public Semester Semester { get; set; } = null!;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
