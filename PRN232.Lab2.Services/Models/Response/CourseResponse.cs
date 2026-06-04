using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace PRN232.Lab2.Services.Models.Response
{
    [XmlRoot("Course")]
    public class CourseResponse
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
        public int SemesterId { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public SemesterResponse? Semester { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [XmlArray("Enrollments")]
        public List<EnrollmentResponse>? Enrollments { get; set; }
    }
}
