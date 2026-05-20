using System;
using System.Collections.Generic;

namespace PRN232.Lab1.Services.Models.Response
{
    public class SemesterResponse
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<CourseResponse>? Courses { get; set; }
    }
}
