using PRN232.Lab1.Services.Models.Business;
using PRN232.Lab1.Services.Models.Request;
using System.Threading.Tasks;

namespace PRN232.Lab1.Services.Interfaces
{
    public interface ICourseService
    {
        Task<PagedBo<CourseBo>> GetCoursesAsync(QueryBo query);
        Task<CourseBo?> GetCourseByIdAsync(int id, string expand);
        Task<CourseBo> CreateCourseAsync(CreateCourseRequest request);
        Task<CourseBo?> UpdateCourseAsync(int id, UpdateCourseRequest request);
        Task<bool> DeleteCourseAsync(int id);
    }
}
