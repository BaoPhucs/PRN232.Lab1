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
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;

        public EnrollmentService(IEnrollmentRepository enrollmentRepository)
        {
            _enrollmentRepository = enrollmentRepository;
        }

        public async Task<EnrollmentBo?> GetEnrollmentByIdAsync(int id, string expand)
        {
            var query = _enrollmentRepository.GetQueryable();

            if (!string.IsNullOrEmpty(expand))
            {
                if (expand.Contains("student")) query = query.Include(e => e.Student);
                if (expand.Contains("course")) query = query.Include(e => e.Course);
            }

            var enrollment = await query.FirstOrDefaultAsync(e => e.EnrollmentId == id);
            if (enrollment == null) return null;

            return MapToBo(enrollment);
        }

        public async Task<PagedBo<EnrollmentBo>> GetEnrollmentsAsync(QueryBo query)
        {
            var dbQuery = _enrollmentRepository.GetQueryable();

            if (!string.IsNullOrEmpty(query.Search))
            {
                var search = query.Search.ToLower();
                dbQuery = dbQuery.Where(e =>
                    e.Status.ToLower().Contains(search) ||
                    e.Student.FullName.ToLower().Contains(search) ||
                    e.Course.CourseName.ToLower().Contains(search));
            }

            if (!string.IsNullOrEmpty(query.Expand))
            {
                if (query.Expand.Contains("student")) dbQuery = dbQuery.Include(e => e.Student);
                if (query.Expand.Contains("course")) dbQuery = dbQuery.Include(e => e.Course);
            }

            if (!string.IsNullOrEmpty(query.Sort))
            {
                var sort = query.Sort.ToLower().Trim();
                if (sort == "enrolldate") dbQuery = dbQuery.OrderBy(e => e.EnrollDate);
                else if (sort == "-enrolldate") dbQuery = dbQuery.OrderByDescending(e => e.EnrollDate);
                else if (sort == "status") dbQuery = dbQuery.OrderBy(e => e.Status);
                else if (sort == "-status") dbQuery = dbQuery.OrderByDescending(e => e.Status);
                else dbQuery = dbQuery.OrderBy(e => e.EnrollmentId);
            }
            else dbQuery = dbQuery.OrderBy(e => e.EnrollmentId);

            var totalItems = await dbQuery.CountAsync();
            var enrollments = await dbQuery.Skip((query.Page - 1) * query.Size).Take(query.Size).ToListAsync();

            return new PagedBo<EnrollmentBo>
            {
                Items = enrollments.Select(MapToBo).ToList(),
                TotalItems = totalItems
            };
        }

        public async Task<EnrollmentBo> CreateEnrollmentAsync(CreateEnrollmentRequest request)
        {
            var entity = new Enrollment
            {
                StudentId = request.StudentId,
                CourseId = request.CourseId,
                EnrollDate = request.EnrollDate.ToUniversalTime(),
                Status = request.Status
            };
            await _enrollmentRepository.AddAsync(entity);
            return MapToBo(entity);
        }

        public async Task<EnrollmentBo?> UpdateEnrollmentAsync(int id, UpdateEnrollmentRequest request)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);
            if (enrollment == null) return null;

            if (request.EnrollDate.HasValue) enrollment.EnrollDate = request.EnrollDate.Value.ToUniversalTime();
            if (!string.IsNullOrWhiteSpace(request.Status)) enrollment.Status = request.Status;

            _enrollmentRepository.Update(enrollment);
            return MapToBo(enrollment);
        }

        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);
            if (enrollment == null) return false;
            _enrollmentRepository.Delete(enrollment);
            return true;
        }

        private EnrollmentBo MapToBo(Enrollment e) => new EnrollmentBo
        {
            EnrollmentId = e.EnrollmentId,
            StudentId = e.StudentId,
            CourseId = e.CourseId,
            EnrollDate = e.EnrollDate,
            Status = e.Status,
            Student = e.Student != null ? new StudentBo
            {
                StudentId = e.Student.StudentId,
                FullName = e.Student.FullName,
                Email = e.Student.Email,
                DateOfBirth = e.Student.DateOfBirth
            } : null,
            Course = e.Course != null ? new CourseBo
            {
                CourseId = e.Course.CourseId,
                CourseName = e.Course.CourseName,
                SemesterId = e.Course.SemesterId
            } : null
        };
    }
}
