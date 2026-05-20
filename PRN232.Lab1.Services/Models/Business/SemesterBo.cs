using System;
using System.Collections.Generic;

namespace PRN232.Lab1.Services.Models.Business
{
    public class SemesterBo
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<CourseBo>? Courses { get; set; } = new();
    }
}
