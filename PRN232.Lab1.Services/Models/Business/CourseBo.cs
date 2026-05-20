using System;
using System.Collections.Generic;

namespace PRN232.Lab1.Services.Models.Business
{
    public class CourseBo
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
        public int SemesterId { get; set; }
        public SemesterBo? Semester { get; set; }
        public List<EnrollmentBo>? Enrollments { get; set; } = new();
    }
}
