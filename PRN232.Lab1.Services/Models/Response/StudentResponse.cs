using System;
using System.Collections.Generic;

namespace PRN232.Lab1.Services.Models.Response
{
    public class StudentResponse
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        // Populated when ?expand=enrollments
        public List<EnrollmentResponse>? Enrollments { get; set; }
    }
}
