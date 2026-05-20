using PRN232.Lab1.Services.Models.Business;
using PRN232.Lab1.Services.Models.Request;
using System.Threading.Tasks;

namespace PRN232.Lab1.Services.Interfaces
{
    public interface IStudentService
    {
        Task<PagedBo<StudentBo>> GetStudentsAsync(QueryBo query);
        Task<StudentBo?> GetStudentByIdAsync(int id, string expand = "");
        Task<StudentBo> CreateStudentAsync(CreateStudentRequest request);
        Task<StudentBo?> UpdateStudentAsync(int id, UpdateStudentRequest request);
        Task<bool> DeleteStudentAsync(int id);
    }
}
