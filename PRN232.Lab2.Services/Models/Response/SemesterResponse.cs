using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace PRN232.Lab2.Services.Models.Response
{
    [XmlRoot("Semester")]
    public class SemesterResponse
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [XmlArray("Courses")]
        public List<CourseResponse>? Courses { get; set; }
    }
}
