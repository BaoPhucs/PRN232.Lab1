using PRN232.Lab1.Services.Models.Business;
using PRN232.Lab1.Services.Models.Request;
using System.Threading.Tasks;

namespace PRN232.Lab1.Services.Interfaces
{
    public interface ISubjectService
    {
        Task<PagedBo<SubjectBo>> GetSubjectsAsync(QueryBo query);
        Task<SubjectBo?> GetSubjectByIdAsync(int id);
        Task<SubjectBo> CreateSubjectAsync(CreateSubjectRequest request);
        Task<SubjectBo?> UpdateSubjectAsync(int id, UpdateSubjectRequest request);
        Task<bool> DeleteSubjectAsync(int id);
    }
}
