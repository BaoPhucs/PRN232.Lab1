using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab3.CourseService.Services.Models.Request
{
    public class UpdateSemesterRequest
    {
        [StringLength(100)]
        public string? SemesterName { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}
