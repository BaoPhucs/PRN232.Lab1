using System;

namespace PRN232.Lab1.Services.Models.Request
{
    public class CreateEnrollmentRequest
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollDate { get; set; }
        public string Status { get; set; } = "Studying";
    }
}
