using PRN232.Lab1.Services.Models.Business;
using PRN232.Lab1.Services.Models.Request;
using PRN232.Lab1.Services.Models.Response;
using System.Threading.Tasks;

namespace PRN232.Lab1.Services.Interfaces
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
