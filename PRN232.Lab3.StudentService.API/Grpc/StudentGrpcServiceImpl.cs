using Grpc.Core;
using PRN232.Lab3.Protos;
using PRN232.Lab3.StudentService.Services.Interfaces;

namespace PRN232.Lab3.StudentService.API.Grpc
{
    /// <summary>
    /// gRPC server consumed by Course Service to verify student existence / fetch student
    /// details without ever touching Student Service's database directly.
    /// </summary>
    public class StudentGrpcServiceImpl : StudentGrpcService.StudentGrpcServiceBase
    {
        private readonly IStudentService _studentService;

        public StudentGrpcServiceImpl(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public override async Task<StudentReply> GetStudentById(StudentByIdRequest request, ServerCallContext context)
        {
            var student = await _studentService.GetStudentByIdAsync(request.StudentId);
            if (student == null)
                return new StudentReply { Found = false };

            return new StudentReply
            {
                Found = true,
                StudentId = student.StudentId,
                StudentCode = student.StudentCode,
                FullName = student.FullName,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber ?? ""
            };
        }

        public override async Task<StudentExistsReply> StudentExists(StudentByIdRequest request, ServerCallContext context)
        {
            var exists = await _studentService.ExistsAsync(request.StudentId);
            return new StudentExistsReply { Exists = exists };
        }
    }
}
