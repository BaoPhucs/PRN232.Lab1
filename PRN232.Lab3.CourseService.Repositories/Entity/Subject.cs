namespace PRN232.Lab3.CourseService.Repositories.Entity
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; } = "";
        public string SubjectName { get; set; } = "";
        public int Credit { get; set; }
    }
}
