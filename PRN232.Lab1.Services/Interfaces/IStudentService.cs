using PRN232.Lab1.Services.Models.Business;
using PRN232.Lab1.Services.Models.Request;
using PRN232.Lab1.Services.Models.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PRN232.Lab1.Services.Interfaces
{
    public interface IStudentService
    {
        Task<PagedBo<StudentResponse>> GetStudentsAsync(QueryRequest query);
        Task<StudentResponse?> GetStudentByIdAsync(int id, string expand = "");
        Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request);
        Task<StudentResponse?> UpdateStudentAsync(int id, UpdateStudentRequest request);
        Task<bool> DeleteStudentAsync(int id);
        Task<IEnumerable<EnrollmentResponse>?> GetEnrollmentsByStudentAsync(int studentId);
        Task<IEnumerable<CourseResponse>?> GetCoursesByStudentAsync(int studentId);
    }
}
