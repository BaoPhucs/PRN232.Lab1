using PRN232.Lab3.Common.Models;
using PRN232.Lab3.CourseService.Services.Models.Business;
using PRN232.Lab3.CourseService.Services.Models.Request;
using PRN232.Lab3.CourseService.Services.Models.Response;

namespace PRN232.Lab3.CourseService.Services.Interfaces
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
