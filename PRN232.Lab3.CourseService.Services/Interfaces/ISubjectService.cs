using PRN232.Lab3.Common.Models;
using PRN232.Lab3.CourseService.Services.Models.Business;
using PRN232.Lab3.CourseService.Services.Models.Request;
using PRN232.Lab3.CourseService.Services.Models.Response;

namespace PRN232.Lab3.CourseService.Services.Interfaces
{
    public interface ISubjectService
    {
        Task<PagedBo<SubjectResponse>> GetSubjectsAsync(QueryRequest query);
        Task<SubjectResponse?> GetSubjectByIdAsync(int id);
        Task<SubjectResponse> CreateSubjectAsync(CreateSubjectRequest request);
        Task<SubjectResponse?> UpdateSubjectAsync(int id, UpdateSubjectRequest request);
        Task<bool> DeleteSubjectAsync(int id);
    }
}
