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
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repo;
        private readonly IEnrollmentRepository _enrollmentRepo;

        public CourseService(ICourseRepository repo, IEnrollmentRepository enrollmentRepo)
        {
            _repo = repo;
            _enrollmentRepo = enrollmentRepo;
        }

        public async Task<PagedBo<CourseResponse>> GetCoursesAsync(QueryRequest query)
        {
            var q = _repo.GetQueryable();
            var page = query.Page > 0 ? query.Page : 1;
            var size = query.Size > 0 ? query.Size : 10;

            if (!string.IsNullOrEmpty(query.Expand))
            {
                if (query.Expand.Contains("semester")) q = q.Include(c => c.Semester);
                if (query.Expand.Contains("enrollments")) q = q.Include(c => c.Enrollments).ThenInclude(e => e.Student);
            }

            if (!string.IsNullOrEmpty(query.Search))
            {
                var s = query.Search.ToLower();
                q = q.Where(x => x.CourseName.ToLower().Contains(s));
            }

            q = query.Sort?.ToLower().Trim() switch
            {
                "coursename"  => q.OrderBy(x => x.CourseName),
                "-coursename" => q.OrderByDescending(x => x.CourseName),
                _             => q.OrderBy(x => x.CourseId)
            };

            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();
            return new PagedBo<CourseResponse> { Items = items.Select(x => MapToResponse(x, query.Expand)).ToList(), TotalItems = total };
        }

        public async Task<CourseResponse?> GetCourseByIdAsync(int id, string expand)
        {
            var q = _repo.GetQueryable();
            if (!string.IsNullOrEmpty(expand))
            {
                if (expand.Contains("semester")) q = q.Include(c => c.Semester);
                if (expand.Contains("enrollments")) q = q.Include(c => c.Enrollments).ThenInclude(e => e.Student);
            }
            var entity = await q.FirstOrDefaultAsync(c => c.CourseId == id);
            return entity == null ? null : MapToResponse(entity, expand);
        }

        public async Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request)
        {
            var entity = new Course { CourseName = request.CourseName, SemesterId = request.SemesterId };
            await _repo.AddAsync(entity);
            return MapToResponse(entity, "");
        }

        public async Task<CourseResponse?> UpdateCourseAsync(int id, UpdateCourseRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            if (!string.IsNullOrWhiteSpace(request.CourseName)) entity.CourseName = request.CourseName;
            if (request.SemesterId.HasValue && request.SemesterId.Value > 0) entity.SemesterId = request.SemesterId.Value;
            _repo.Update(entity);
            return MapToResponse(entity, "");
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;
            _repo.Delete(entity);
            return true;
        }

        public async Task<PagedBo<EnrollmentResponse>?> GetEnrollmentsByCourseAsync(int courseId, QueryRequest query)
        {
            if (!await _repo.GetQueryable().AnyAsync(c => c.CourseId == courseId)) return null;

            var page = query.Page > 0 ? query.Page : 1;
            var size = query.Size > 0 ? query.Size : 10;
            var expandStudent = !string.IsNullOrEmpty(query.Expand) && query.Expand.Contains("student");

            var q = _enrollmentRepo.GetQueryable().Where(e => e.CourseId == courseId);

            if (expandStudent || !string.IsNullOrEmpty(query.Search))
                q = q.Include(e => e.Student);

            if (!string.IsNullOrEmpty(query.Search))
            {
                var s = query.Search.ToLower();
                q = q.Where(e => e.Status.ToLower().Contains(s)
                    || (e.Student != null && e.Student.FullName.ToLower().Contains(s)));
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

            return new PagedBo<EnrollmentResponse>
            {
                TotalItems = total,
                Items = items.Select(e => new EnrollmentResponse
                {
                    EnrollmentId = e.EnrollmentId,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate,
                    Status = e.Status,
                    Student = expandStudent && e.Student != null
                        ? new StudentResponse { StudentId = e.Student.StudentId, StudentCode = e.Student.StudentCode, FullName = e.Student.FullName, Email = e.Student.Email, DateOfBirth = e.Student.DateOfBirth, PhoneNumber = e.Student.PhoneNumber }
                        : null
                }).ToList()
            };
        }

        public async Task<PagedBo<StudentResponse>?> GetStudentsByCourseAsync(int courseId, QueryRequest query)
        {
            if (!await _repo.GetQueryable().AnyAsync(c => c.CourseId == courseId)) return null;

            var page = query.Page > 0 ? query.Page : 1;
            var size = query.Size > 0 ? query.Size : 10;

            IQueryable<Enrollment> q = _enrollmentRepo.GetQueryable()
                .Where(e => e.CourseId == courseId)
                .Include(e => e.Student);

            if (!string.IsNullOrEmpty(query.Search))
            {
                var s = query.Search.ToLower();
                q = q.Where(e => e.Student != null &&
                    (e.Student.FullName.ToLower().Contains(s) || e.Student.Email.ToLower().Contains(s)));
            }

            q = query.Sort?.ToLower().Trim() switch
            {
                "fullname"  => q.OrderBy(e => e.Student!.FullName),
                "-fullname" => q.OrderByDescending(e => e.Student!.FullName),
                _           => q.OrderBy(e => e.Student!.StudentId)
            };

            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();

            return new PagedBo<StudentResponse>
            {
                TotalItems = total,
                Items = items
                    .Where(e => e.Student != null)
                    .Select(e => new StudentResponse
                    {
                        StudentId = e.Student!.StudentId,
                        StudentCode = e.Student.StudentCode,
                        FullName = e.Student.FullName,
                        Email = e.Student.Email,
                        DateOfBirth = e.Student.DateOfBirth,
                        PhoneNumber = e.Student.PhoneNumber
                    }).ToList()
            };
        }

        // BO used internally as intermediate business model
        private CourseBo MapToBo(Course c) => new() { CourseId = c.CourseId, CourseName = c.CourseName, SemesterId = c.SemesterId };

        private CourseResponse MapToResponse(Course c, string? expand) => new()
        {
            CourseId = c.CourseId,
            CourseName = c.CourseName,
            SemesterId = c.SemesterId,
            Semester = !string.IsNullOrEmpty(expand) && expand.Contains("semester") && c.Semester != null
                ? new SemesterResponse { SemesterId = c.Semester.SemesterId, SemesterName = c.Semester.SemesterName, StartDate = c.Semester.StartDate, EndDate = c.Semester.EndDate }
                : null,
            Enrollments = !string.IsNullOrEmpty(expand) && expand.Contains("enrollments") && c.Enrollments != null
                ? c.Enrollments.Select(e => new EnrollmentResponse
                {
                    EnrollmentId = e.EnrollmentId,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate,
                    Status = e.Status,
                    Student = e.Student != null
                        ? new StudentResponse { StudentId = e.Student.StudentId, StudentCode = e.Student.StudentCode, FullName = e.Student.FullName, Email = e.Student.Email, DateOfBirth = e.Student.DateOfBirth, PhoneNumber = e.Student.PhoneNumber }
                        : null
                }).ToList()
                : null
        };
    }
}
