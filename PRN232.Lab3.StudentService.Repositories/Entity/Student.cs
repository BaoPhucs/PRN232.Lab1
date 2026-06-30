namespace PRN232.Lab3.StudentService.Repositories.Entity
{
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentCode { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
