using System.Xml.Serialization;

namespace PRN232.Lab3.CourseService.Services.Models.Response
{
    [XmlRoot("Subject")]
    public class SubjectResponse
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; } = "";
        public string SubjectName { get; set; } = "";
        public int Credit { get; set; }
    }
}
