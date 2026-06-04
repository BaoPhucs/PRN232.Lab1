using System;
using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab2.Services.Models.Request
{
    public class CreateEnrollmentRequest
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "StudentId must be a positive integer")]
        public int StudentId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "CourseId must be a positive integer")]
        public int CourseId { get; set; }

        [Required]
        public DateTime EnrollDate { get; set; }

        [Required]
        [RegularExpression("^(Studying|Passed|Failed)$", ErrorMessage = "Status must be Studying, Passed, or Failed")]
        public string Status { get; set; } = "Studying";
    }
}
