using PRN232.Lab2.Services.Models.Business;
using PRN232.Lab2.Services.Models.Request;
using PRN232.Lab2.Services.Models.Response;
using System.Threading.Tasks;

namespace PRN232.Lab2.Services.Interfaces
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
