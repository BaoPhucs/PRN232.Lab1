using PRN232.Lab3.Common.Models;
using PRN232.Lab3.CourseService.Services.Models.Business;
using PRN232.Lab3.CourseService.Services.Models.Request;
using PRN232.Lab3.CourseService.Services.Models.Response;

namespace PRN232.Lab3.CourseService.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<PagedBo<EnrollmentResponse>> GetEnrollmentsAsync(QueryRequest query);
        Task<EnrollmentResponse?> GetEnrollmentByIdAsync(int id, string expand);
        Task<EnrollmentResponse> CreateEnrollmentAsync(CreateEnrollmentRequest request);
        Task<EnrollmentResponse?> UpdateEnrollmentAsync(int id, UpdateEnrollmentRequest request);
        Task<bool> DeleteEnrollmentAsync(int id);
    }
}
