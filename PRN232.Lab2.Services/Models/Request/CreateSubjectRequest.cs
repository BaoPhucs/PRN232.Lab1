using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab2.Services.Models.Request
{
    public class CreateSubjectRequest
    {
        [Required]
        [StringLength(20)]
        public string SubjectCode { get; set; } = "";

        [Required]
        [StringLength(200)]
        public string SubjectName { get; set; } = "";

        [Required]
        [Range(1, 30, ErrorMessage = "Credit must be between 1 and 30")]
        public int Credit { get; set; }
    }
}
