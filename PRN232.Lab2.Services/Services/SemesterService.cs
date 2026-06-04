using Microsoft.EntityFrameworkCore;
using PRN232.Lab2.Repositories.Entity;
using PRN232.Lab2.Repositories.Interfaces;
using PRN232.Lab2.Services.Interfaces;
using PRN232.Lab2.Services.Models.Business;
using PRN232.Lab2.Services.Models.Request;
using PRN232.Lab2.Services.Models.Response;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.Lab2.Services.Services
{
    public class SemesterService : ISemesterService
    {
        private readonly ISemesterRepository _repo;
        public SemesterService(ISemesterRepository repo) => _repo = repo;

        public async Task<PagedBo<SemesterResponse>> GetSemestersAsync(QueryRequest query)
        {
            var q = _repo.GetQueryable();
            var page = query.Page > 0 ? query.Page : 1;
            var size = query.Size > 0 ? query.Size : 10;

            if (!string.IsNullOrEmpty(query.Expand) && query.Expand.Contains("courses"))
                q = q.Include(s => s.Courses);

            if (!string.IsNullOrEmpty(query.Search))
            {
                var s = query.Search.ToLower();
                q = q.Where(x => x.SemesterName.ToLower().Contains(s));
            }

            q = query.Sort?.ToLower().Trim() switch
            {
                "semestername"  => q.OrderBy(x => x.SemesterName),
                "-semestername" => q.OrderByDescending(x => x.SemesterName),
                "startdate"     => q.OrderBy(x => x.StartDate),
                "-startdate"    => q.OrderByDescending(x => x.StartDate),
                _               => q.OrderBy(x => x.SemesterId)
            };

            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();
            return new PagedBo<SemesterResponse> { Items = items.Select(x => MapToResponse(x, query.Expand)).ToList(), TotalItems = total };
        }

        public async Task<SemesterResponse?> GetSemesterByIdAsync(int id, string expand = "")
        {
            var q = _repo.GetQueryable();
            if (!string.IsNullOrEmpty(expand) && expand.Contains("courses"))
                q = q.Include(s => s.Courses);
            var entity = await q.FirstOrDefaultAsync(s => s.SemesterId == id);
            return entity == null ? null : MapToResponse(entity, expand);
        }

        public async Task<SemesterResponse> CreateSemesterAsync(CreateSemesterRequest request)
        {
            var entity = new Semester { SemesterName = request.SemesterName, StartDate = request.StartDate.ToUniversalTime(), EndDate = request.EndDate.ToUniversalTime() };
            await _repo.AddAsync(entity);
            return MapToResponse(entity, "");
        }

        public async Task<SemesterResponse?> UpdateSemesterAsync(int id, UpdateSemesterRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            if (!string.IsNullOrWhiteSpace(request.SemesterName)) entity.SemesterName = request.SemesterName;
            if (request.StartDate.HasValue) entity.StartDate = request.StartDate.Value.ToUniversalTime();
            if (request.EndDate.HasValue) entity.EndDate = request.EndDate.Value.ToUniversalTime();
            _repo.Update(entity);
            return MapToResponse(entity, "");
        }

        public async Task<bool> DeleteSemesterAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;
            _repo.Delete(entity);
            return true;
        }

        // BO used internally as intermediate business model
        private SemesterBo MapToBo(Semester s) => new() { SemesterId = s.SemesterId, SemesterName = s.SemesterName, StartDate = s.StartDate, EndDate = s.EndDate };

        private SemesterResponse MapToResponse(Semester s, string? expand) => new()
        {
            SemesterId = s.SemesterId,
            SemesterName = s.SemesterName,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            Courses = !string.IsNullOrEmpty(expand) && expand.Contains("courses") && s.Courses != null
                ? s.Courses.Select(c => new CourseResponse { CourseId = c.CourseId, CourseName = c.CourseName, SemesterId = c.SemesterId }).ToList()
                : null
        };
    }
}
