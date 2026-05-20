namespace PRN232.Lab1.Services.Models.Request
{
    public class CreateSubjectRequest
    {
        public string SubjectCode { get; set; } = "";
        public string SubjectName { get; set; } = "";
        public int Credit { get; set; }
    }
}
