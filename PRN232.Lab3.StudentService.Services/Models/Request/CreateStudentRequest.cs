using System.ComponentModel.DataAnnotations;
using PRN232.Lab3.StudentService.Services.Validators;

namespace PRN232.Lab3.StudentService.Services.Models.Request
{
    public class CreateStudentRequest
    {
        [Required]
        [FptuStudentCode]
        public string StudentCode { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = "";

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Phone]
        [StringLength(15)]
        public string? PhoneNumber { get; set; }
    }
}
