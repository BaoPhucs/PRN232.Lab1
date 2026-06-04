using System;
using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab2.Services.Models.Request
{
    public class UpdateSemesterRequest
    {
        [StringLength(100)]
        public string? SemesterName { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}
