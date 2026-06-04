using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab2.Services.Models.Request
{
    public class CreateCourseRequest
    {
        [Required]
        [StringLength(200)]
        public string CourseName { get; set; } = "";

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "SemesterId must be a positive integer")]
        public int SemesterId { get; set; }
    }
}
