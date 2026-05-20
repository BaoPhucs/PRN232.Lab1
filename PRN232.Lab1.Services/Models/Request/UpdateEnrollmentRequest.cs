using System;

namespace PRN232.Lab1.Services.Models.Request
{
    public class UpdateEnrollmentRequest
    {
        public DateTime? EnrollDate { get; set; }
        public string? Status { get; set; }
    }
}
