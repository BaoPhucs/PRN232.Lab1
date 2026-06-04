using PRN232.Lab2.Services.Models.Business;
using PRN232.Lab2.Services.Models.Request;
using PRN232.Lab2.Services.Models.Response;
using System.Threading.Tasks;

namespace PRN232.Lab2.Services.Interfaces
{
    public interface ICourseService
    {
        Task<PagedBo<CourseResponse>> GetCoursesAsync(QueryRequest query);
        Task<CourseResponse?> GetCourseByIdAsync(int id, string expand);
        Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request);
        Task<CourseResponse?> UpdateCourseAsync(int id, UpdateCourseRequest request);
        Task<bool> DeleteCourseAsync(int id);
        Task<PagedBo<StudentResponse>?> GetStudentsByCourseAsync(int courseId, QueryRequest query);
        Task<PagedBo<EnrollmentResponse>?> GetEnrollmentsByCourseAsync(int courseId, QueryRequest query);
    }
}
