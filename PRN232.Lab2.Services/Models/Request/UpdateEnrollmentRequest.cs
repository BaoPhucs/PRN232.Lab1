using System;
using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab2.Services.Models.Request
{
    public class UpdateEnrollmentRequest
    {
        public DateTime? EnrollDate { get; set; }

        [RegularExpression("^(Studying|Passed|Failed)$", ErrorMessage = "Status must be Studying, Passed, or Failed")]
        public string? Status { get; set; }
    }
}
