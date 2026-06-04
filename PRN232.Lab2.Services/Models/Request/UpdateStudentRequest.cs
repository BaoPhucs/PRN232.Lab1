using System;
using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab2.Services.Models.Request
{
    public class UpdateStudentRequest
    {
        [StringLength(100)]
        public string? FullName { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [Phone]
        [StringLength(15)]
        public string? PhoneNumber { get; set; }
    }
}
