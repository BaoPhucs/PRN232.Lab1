using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PRN232.Lab1.Services.Models.Response
{
    public class StudentResponse
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<EnrollmentResponse>? Enrollments { get; set; }
    }
}
