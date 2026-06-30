using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab3.CourseService.Services.Models.Request
{
    public class UpdateSubjectRequest
    {
        [StringLength(20)]
        public string? SubjectCode { get; set; }

        [StringLength(200)]
        public string? SubjectName { get; set; }

        [Range(1, 30, ErrorMessage = "Credit must be between 1 and 30")]
        public int? Credit { get; set; }
    }
}
