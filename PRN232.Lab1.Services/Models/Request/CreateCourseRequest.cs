namespace PRN232.Lab1.Services.Models.Request
{
    public class CreateCourseRequest
    {
        public string CourseName { get; set; } = "";
        public int SemesterId { get; set; }
    }
}
