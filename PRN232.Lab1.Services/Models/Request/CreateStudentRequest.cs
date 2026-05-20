using System;

namespace PRN232.Lab1.Services.Models.Request
{
    public class CreateStudentRequest
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
    }
}
