using PRN232.Lab3.Common.Models;
using PRN232.Lab3.StudentService.Services.Models.Business;
using PRN232.Lab3.StudentService.Services.Models.Request;
using PRN232.Lab3.StudentService.Services.Models.Response;

namespace PRN232.Lab3.StudentService.Services.Interfaces
{
    public interface IStudentService
    {
        Task<PagedBo<StudentResponse>> GetStudentsAsync(QueryRequest query);
        Task<StudentResponse?> GetStudentByIdAsync(int id);
        Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request);
        Task<StudentResponse?> UpdateStudentAsync(int id, UpdateStudentRequest request);
        Task<bool> DeleteStudentAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
