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
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _repo;
        public EnrollmentService(IEnrollmentRepository repo) => _repo = repo;

        public async Task<PagedBo<EnrollmentResponse>> GetEnrollmentsAsync(QueryRequest query)
        {
            var q = _repo.GetQueryable();
            var page = query.Page > 0 ? query.Page : 1;
            var size = query.Size > 0 ? query.Size : 10;

            // Always join Student + Course for search; conditionally include in result
            q = q.Include(e => e.Student).Include(e => e.Course);

            if (!string.IsNullOrEmpty(query.Search))
            {
                var s = query.Search.ToLower();
                q = q.Where(e => e.Status.ToLower().Contains(s)
                    || e.Student.FullName.ToLower().Contains(s)
                    || e.Course.CourseName.ToLower().Contains(s));
            }

            q = query.Sort?.ToLower().Trim() switch
            {
                "enrolldate"  => q.OrderBy(e => e.EnrollDate),
                "-enrolldate" => q.OrderByDescending(e => e.EnrollDate),
                "status"      => q.OrderBy(e => e.Status),
                "-status"     => q.OrderByDescending(e => e.Status),
                _             => q.OrderBy(e => e.EnrollmentId)
            };

            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();
            return new PagedBo<EnrollmentResponse> { Items = items.Select(x => MapToResponse(x, query.Expand)).ToList(), TotalItems = total };
        }

        public async Task<EnrollmentResponse?> GetEnrollmentByIdAsync(int id, string expand)
        {
            var q = _repo.GetQueryable();
            if (!string.IsNullOrEmpty(expand))
            {
                if (expand.Contains("student")) q = q.Include(e => e.Student);
                if (expand.Contains("course")) q = q.Include(e => e.Course);
            }
            var entity = await q.FirstOrDefaultAsync(e => e.EnrollmentId == id);
            return entity == null ? null : MapToResponse(entity, expand);
        }

        public async Task<EnrollmentResponse> CreateEnrollmentAsync(CreateEnrollmentRequest request)
        {
            var entity = new Enrollment { StudentId = request.StudentId, CourseId = request.CourseId, EnrollDate = request.EnrollDate.ToUniversalTime(), Status = request.Status };
            await _repo.AddAsync(entity);
            return MapToResponse(entity, "");
        }

        public async Task<EnrollmentResponse?> UpdateEnrollmentAsync(int id, UpdateEnrollmentRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            if (request.EnrollDate.HasValue) entity.EnrollDate = request.EnrollDate.Value.ToUniversalTime();
            if (!string.IsNullOrWhiteSpace(request.Status)) entity.Status = request.Status;
            _repo.Update(entity);
            return MapToResponse(entity, "");
        }

        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;
            _repo.Delete(entity);
            return true;
        }

        // BO used internally as intermediate business model
        private EnrollmentBo MapToBo(Enrollment e) => new() { EnrollmentId = e.EnrollmentId, StudentId = e.StudentId, CourseId = e.CourseId, EnrollDate = e.EnrollDate, Status = e.Status };

        private EnrollmentResponse MapToResponse(Enrollment e, string? expand) => new()
        {
            EnrollmentId = e.EnrollmentId,
            StudentId = e.StudentId,
            CourseId = e.CourseId,
            EnrollDate = e.EnrollDate,
            Status = e.Status,
            Student = !string.IsNullOrEmpty(expand) && expand.Contains("student") && e.Student != null
                ? new StudentResponse { StudentId = e.Student.StudentId, StudentCode = e.Student.StudentCode, FullName = e.Student.FullName, Email = e.Student.Email, DateOfBirth = e.Student.DateOfBirth, PhoneNumber = e.Student.PhoneNumber }
                : null,
            Course = !string.IsNullOrEmpty(expand) && expand.Contains("course") && e.Course != null
                ? new CourseResponse { CourseId = e.Course.CourseId, CourseName = e.Course.CourseName, SemesterId = e.Course.SemesterId }
                : null
        };
    }
}
