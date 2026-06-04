using System;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace PRN232.Lab2.Services.Models.Response
{
    [XmlRoot("Enrollment")]
    public class EnrollmentResponse
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollDate { get; set; }
        public string Status { get; set; } = "";
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public StudentResponse? Student { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public CourseResponse? Course { get; set; }
    }
}
