using PRN232.Lab1.Services.Models.Business;
using PRN232.Lab1.Services.Models.Request;
using System.Threading.Tasks;

namespace PRN232.Lab1.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<PagedBo<EnrollmentBo>> GetEnrollmentsAsync(QueryBo query);
        Task<EnrollmentBo?> GetEnrollmentByIdAsync(int id, string expand);
        Task<EnrollmentBo> CreateEnrollmentAsync(CreateEnrollmentRequest request);
        Task<EnrollmentBo?> UpdateEnrollmentAsync(int id, UpdateEnrollmentRequest request);
        Task<bool> DeleteEnrollmentAsync(int id);
    }
}
