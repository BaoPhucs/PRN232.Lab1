using PRN232.Lab1.Services.Models.Business;
using PRN232.Lab1.Services.Models.Request;
using PRN232.Lab1.Services.Models.Response;
using System.Threading.Tasks;

namespace PRN232.Lab1.Services.Interfaces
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
