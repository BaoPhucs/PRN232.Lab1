using System;

namespace PRN232.Lab2.Services.Models.Business
{
    public class EnrollmentBo
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public StudentBo? Student { get; set; }
        public int CourseId { get; set; }
        public CourseBo? Course { get; set; }
        public DateTime EnrollDate { get; set; }
        public string Status { get; set; } = "";
    }
}
