using System.Text.Json.Serialization;

namespace PRN232.Lab1.Services.Models.Response
{
    public class CourseResponse
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
        public int SemesterId { get; set; }
        public SemesterResponse? Semester { get; set; }
    }
}
