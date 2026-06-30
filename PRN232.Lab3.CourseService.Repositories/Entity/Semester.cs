namespace PRN232.Lab3.CourseService.Repositories.Entity
{
    public class Semester
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
