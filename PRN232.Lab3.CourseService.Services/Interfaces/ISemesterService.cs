using PRN232.Lab3.Common.Models;
using PRN232.Lab3.CourseService.Services.Models.Business;
using PRN232.Lab3.CourseService.Services.Models.Request;
using PRN232.Lab3.CourseService.Services.Models.Response;

namespace PRN232.Lab3.CourseService.Services.Interfaces
{
    public interface ISemesterService
    {
        Task<PagedBo<SemesterResponse>> GetSemestersAsync(QueryRequest query);
        Task<SemesterResponse?> GetSemesterByIdAsync(int id, string expand = "");
        Task<SemesterResponse> CreateSemesterAsync(CreateSemesterRequest request);
        Task<SemesterResponse?> UpdateSemesterAsync(int id, UpdateSemesterRequest request);
        Task<bool> DeleteSemesterAsync(int id);
    }
}
