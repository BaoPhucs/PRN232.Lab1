using PRN232.Lab1.Services.Models.Business;
using PRN232.Lab1.Services.Models.Request;
using PRN232.Lab1.Services.Models.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PRN232.Lab1.Services.Interfaces
{
    public interface ICourseService
    {
        Task<PagedBo<CourseResponse>> GetCoursesAsync(QueryRequest query);
        Task<CourseResponse?> GetCourseByIdAsync(int id, string expand);
        Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request);
        Task<CourseResponse?> UpdateCourseAsync(int id, UpdateCourseRequest request);
        Task<bool> DeleteCourseAsync(int id);
        Task<IEnumerable<StudentResponse>?> GetStudentsByCourseAsync(int courseId);
        Task<IEnumerable<EnrollmentResponse>?> GetEnrollmentsByCourseAsync(int courseId);
    }
}
