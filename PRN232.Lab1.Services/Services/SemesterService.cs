using Microsoft.EntityFrameworkCore;
using PRN232.Lab1.Repositories.Interfaces;
using PRN232.Lab1.Repositories.Entity;
using PRN232.Lab1.Services.Interfaces;
using PRN232.Lab1.Services.Models.Business;
using PRN232.Lab1.Services.Models.Request;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.Lab1.Services.Services
{
    public class SemesterService : ISemesterService
    {
        private readonly ISemesterRepository _semesterRepository;

        public SemesterService(ISemesterRepository semesterRepository)
        {
            _semesterRepository = semesterRepository;
        }

        public async Task<SemesterBo?> GetSemesterByIdAsync(int id, string expand = "")
        {
            var query = _semesterRepository.GetQueryable();

            if (!string.IsNullOrEmpty(expand) && expand.Contains("courses"))
                query = query.Include(s => s.Courses);

            var semester = await query.FirstOrDefaultAsync(s => s.SemesterId == id);
            if (semester == null) return null;

            return MapToBo(semester);
        }

        public async Task<PagedBo<SemesterBo>> GetSemestersAsync(QueryBo query)
        {
            var dbQuery = _semesterRepository.GetQueryable();

            if (!string.IsNullOrEmpty(query.Expand) && query.Expand.Contains("courses"))
                dbQuery = dbQuery.Include(s => s.Courses);

            if (!string.IsNullOrEmpty(query.Search))
            {
                var search = query.Search.ToLower();
                dbQuery = dbQuery.Where(s => s.SemesterName.ToLower().Contains(search));
            }

            if (!string.IsNullOrEmpty(query.Sort))
            {
                var sort = query.Sort.ToLower().Trim();
                if (sort == "semestername") dbQuery = dbQuery.OrderBy(s => s.SemesterName);
                else if (sort == "-semestername") dbQuery = dbQuery.OrderByDescending(s => s.SemesterName);
                else if (sort == "startdate") dbQuery = dbQuery.OrderBy(s => s.StartDate);
                else if (sort == "-startdate") dbQuery = dbQuery.OrderByDescending(s => s.StartDate);
                else dbQuery = dbQuery.OrderBy(s => s.SemesterId);
            }
            else dbQuery = dbQuery.OrderBy(s => s.SemesterId);

            var totalItems = await dbQuery.CountAsync();
            var semesters = await dbQuery.Skip((query.Page - 1) * query.Size).Take(query.Size).ToListAsync();

            return new PagedBo<SemesterBo>
            {
                Items = semesters.Select(MapToBo).ToList(),
                TotalItems = totalItems
            };
        }

        public async Task<SemesterBo> CreateSemesterAsync(CreateSemesterRequest request)
        {
            var entity = new Semester
            {
                SemesterName = request.SemesterName,
                StartDate = request.StartDate.ToUniversalTime(),
                EndDate = request.EndDate.ToUniversalTime()
            };
            await _semesterRepository.AddAsync(entity);
            return MapToBo(entity);
        }

        public async Task<SemesterBo?> UpdateSemesterAsync(int id, UpdateSemesterRequest request)
        {
            var semester = await _semesterRepository.GetByIdAsync(id);
            if (semester == null) return null;

            if (!string.IsNullOrWhiteSpace(request.SemesterName)) semester.SemesterName = request.SemesterName;
            if (request.StartDate.HasValue) semester.StartDate = request.StartDate.Value.ToUniversalTime();
            if (request.EndDate.HasValue) semester.EndDate = request.EndDate.Value.ToUniversalTime();

            _semesterRepository.Update(semester);
            return MapToBo(semester);
        }

        public async Task<bool> DeleteSemesterAsync(int id)
        {
            var semester = await _semesterRepository.GetByIdAsync(id);
            if (semester == null) return false;
            _semesterRepository.Delete(semester);
            return true;
        }

        private SemesterBo MapToBo(Semester s) => new SemesterBo
        {
            SemesterId = s.SemesterId,
            SemesterName = s.SemesterName,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            Courses = s.Courses?.Select(c => new CourseBo
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                SemesterId = c.SemesterId
            }).ToList()
        };
    }
}
