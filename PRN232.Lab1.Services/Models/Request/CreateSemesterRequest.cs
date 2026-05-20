using System;

namespace PRN232.Lab1.Services.Models.Request
{
    public class CreateSemesterRequest
    {
        public string SemesterName { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
