using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace PRN232.Lab3.CourseService.Services.Models.Response
{
    /// <summary>
    /// Local read-model of a student, populated from gRPC calls to Student Service.
    /// Course Service never reads Student Service's database directly.
    /// </summary>
    [XmlRoot("Student")]
    public class StudentResponse
    {
        public int StudentId { get; set; }
        public string StudentCode { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? PhoneNumber { get; set; }
    }
}
