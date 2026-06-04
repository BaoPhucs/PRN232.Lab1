using System;
using System.Collections.Generic;

namespace PRN232.Lab2.Services.Models.Business
{
    public class StudentBo
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        public List<EnrollmentBo>? Enrollments { get; set; } = new();
    }
}
