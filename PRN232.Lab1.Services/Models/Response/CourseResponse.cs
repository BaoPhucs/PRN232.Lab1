using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PRN232.Lab1.Services.Models.Response
{
    public class CourseResponse
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
        public int SemesterId { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public SemesterResponse? Semester { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<EnrollmentResponse>? Enrollments { get; set; }
    }
}
