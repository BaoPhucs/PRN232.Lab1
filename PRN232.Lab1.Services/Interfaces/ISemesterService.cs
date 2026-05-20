using PRN232.Lab1.Services.Models.Business;
using PRN232.Lab1.Services.Models.Request;
using System.Threading.Tasks;

namespace PRN232.Lab1.Services.Interfaces
{
    public interface ISemesterService
    {
        Task<PagedBo<SemesterBo>> GetSemestersAsync(QueryBo query);
        Task<SemesterBo?> GetSemesterByIdAsync(int id, string expand = "");
        Task<SemesterBo> CreateSemesterAsync(CreateSemesterRequest request);
        Task<SemesterBo?> UpdateSemesterAsync(int id, UpdateSemesterRequest request);
        Task<bool> DeleteSemesterAsync(int id);
    }
}
