namespace PRN232.Lab3.CourseService.Services.Grpc
{
    public class StudentGrpcInfo
    {
        public int StudentId { get; set; }
        public string StudentCode { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string? PhoneNumber { get; set; }
    }

    /// <summary>
    /// Wraps the generated gRPC client so the business layer depends on a plain interface
    /// instead of the Grpc.Net.Client-generated stub directly.
    /// </summary>
    public interface IStudentGrpcClient
    {
        Task<bool> StudentExistsAsync(int studentId);
        Task<StudentGrpcInfo?> GetStudentAsync(int studentId);
    }
}
