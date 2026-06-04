using PRN232.Lab2.Services.Models.Business;
using PRN232.Lab2.Services.Models.Request;
using PRN232.Lab2.Services.Models.Response;
using System.Threading.Tasks;

namespace PRN232.Lab2.Services.Interfaces
{
    public interface IStudentService
    {
        Task<PagedBo<StudentResponse>> GetStudentsAsync(QueryRequest query);
        Task<StudentResponse?> GetStudentByIdAsync(int id, string expand = "");
        Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request);
        Task<StudentResponse?> UpdateStudentAsync(int id, UpdateStudentRequest request);
        Task<bool> DeleteStudentAsync(int id);
        Task<PagedBo<EnrollmentResponse>?> GetEnrollmentsByStudentAsync(int studentId, QueryRequest query);
        Task<PagedBo<CourseResponse>?> GetCoursesByStudentAsync(int studentId, QueryRequest query);
    }
}
