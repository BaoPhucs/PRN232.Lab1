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
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        private readonly IEnrollmentRepository _enrollmentRepo;

        public StudentService(IStudentRepository repo, IEnrollmentRepository enrollmentRepo, ICourseRepository _)
        {
            _repo = repo;
            _enrollmentRepo = enrollmentRepo;
        }

        public async Task<PagedBo<StudentResponse>> GetStudentsAsync(QueryRequest query)
        {
            var q = _repo.GetQueryable();
            var page = query.Page > 0 ? query.Page : 1;
            var size = query.Size > 0 ? query.Size : 10;

            if (!string.IsNullOrEmpty(query.Search))
            {
                var s = query.Search.ToLower();
                q = q.Where(x => x.FullName.ToLower().Contains(s) || x.Email.ToLower().Contains(s));
            }

            q = query.Sort?.ToLower().Trim() switch
            {
                "fullname"  => q.OrderBy(x => x.FullName),
                "-fullname" => q.OrderByDescending(x => x.FullName),
                _           => q.OrderBy(x => x.StudentId)
            };

            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();
            var responses = items.Select(MapToResponse).ToList();

            if (!string.IsNullOrEmpty(query.Expand) && query.Expand.Contains("enrollments"))
            {
                foreach (var r in responses)
                {
                    var enrolls = await _enrollmentRepo.GetQueryable()
                        .Where(e => e.StudentId == r.StudentId)
                        .Include(e => e.Course).ThenInclude(c => c.Semester)
                        .ToListAsync();

                    r.Enrollments = enrolls.Select(e => new EnrollmentResponse
                    {
                        EnrollmentId = e.EnrollmentId, StudentId = e.StudentId, CourseId = e.CourseId,
                        EnrollDate = e.EnrollDate, Status = e.Status,
                        Course = e.Course != null ? new CourseResponse
                        {
                            CourseId = e.Course.CourseId, CourseName = e.Course.CourseName, SemesterId = e.Course.SemesterId,
                            Semester = e.Course.Semester != null ? new SemesterResponse
                            {
                                SemesterId = e.Course.Semester.SemesterId, SemesterName = e.Course.Semester.SemesterName,
                                StartDate = e.Course.Semester.StartDate, EndDate = e.Course.Semester.EndDate
                            } : null
                        } : null
                    }).ToList();
                }
            }

            return new PagedBo<StudentResponse> { Items = responses, TotalItems = total };
        }

        public async Task<StudentResponse?> GetStudentByIdAsync(int id, string expand = "")
        {
            var entity = await _repo.GetQueryable().FirstOrDefaultAsync(s => s.StudentId == id);
            if (entity == null) return null;

            var response = MapToResponse(entity);

            if (!string.IsNullOrEmpty(expand) && expand.Contains("enrollments"))
            {
                var enrolls = await _enrollmentRepo.GetQueryable()
                    .Where(e => e.StudentId == id)
                    .Include(e => e.Course).ThenInclude(c => c.Semester)
                    .ToListAsync();

                response.Enrollments = enrolls.Select(e => new EnrollmentResponse
                {
                    EnrollmentId = e.EnrollmentId, StudentId = e.StudentId, CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate, Status = e.Status,
                    Course = e.Course != null ? new CourseResponse
                    {
                        CourseId = e.Course.CourseId, CourseName = e.Course.CourseName, SemesterId = e.Course.SemesterId,
                        Semester = e.Course.Semester != null ? new SemesterResponse
                        {
                            SemesterId = e.Course.Semester.SemesterId, SemesterName = e.Course.Semester.SemesterName,
                            StartDate = e.Course.Semester.StartDate, EndDate = e.Course.Semester.EndDate
                        } : null
                    } : null
                }).ToList();
            }

            return response;
        }

        public async Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request)
        {
            var entity = new Student
            {
                StudentCode = request.StudentCode,
                FullName = request.FullName,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth.ToUniversalTime(),
                PhoneNumber = request.PhoneNumber
            };
            await _repo.AddAsync(entity);
            return MapToResponse(entity);
        }

        public async Task<StudentResponse?> UpdateStudentAsync(int id, UpdateStudentRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            if (!string.IsNullOrWhiteSpace(request.StudentCode)) entity.StudentCode = request.StudentCode;
            if (!string.IsNullOrWhiteSpace(request.FullName)) entity.FullName = request.FullName;
            if (!string.IsNullOrWhiteSpace(request.Email)) entity.Email = request.Email;
            if (request.DateOfBirth.HasValue) entity.DateOfBirth = request.DateOfBirth.Value.ToUniversalTime();
            if (request.PhoneNumber != null) entity.PhoneNumber = request.PhoneNumber;
            _repo.Update(entity);
            return MapToResponse(entity);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;
            _repo.Delete(entity);
            return true;
        }

        public async Task<PagedBo<EnrollmentResponse>?> GetEnrollmentsByStudentAsync(int studentId, QueryRequest query)
        {
            if (!await _repo.GetQueryable().AnyAsync(s => s.StudentId == studentId)) return null;

            var page = query.Page > 0 ? query.Page : 1;
            var size = query.Size > 0 ? query.Size : 10;
            var expandCourse = !string.IsNullOrEmpty(query.Expand) && query.Expand.Contains("course");
            var expandSemester = expandCourse && query.Expand!.Contains("semester");

            var q = _enrollmentRepo.GetQueryable().Where(e => e.StudentId == studentId);

            if (expandCourse || !string.IsNullOrEmpty(query.Search))
                q = expandSemester
                    ? q.Include(e => e.Course).ThenInclude(c => c.Semester)
                    : q.Include(e => e.Course);

            if (!string.IsNullOrEmpty(query.Search))
            {
                var s = query.Search.ToLower();
                q = q.Where(e => e.Status.ToLower().Contains(s)
                    || (e.Course != null && e.Course.CourseName.ToLower().Contains(s)));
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
                    Course = expandCourse && e.Course != null ? new CourseResponse
                    {
                        CourseId = e.Course.CourseId,
                        CourseName = e.Course.CourseName,
                        SemesterId = e.Course.SemesterId,
                        Semester = expandSemester && e.Course.Semester != null ? new SemesterResponse
                        {
                            SemesterId = e.Course.Semester.SemesterId,
                            SemesterName = e.Course.Semester.SemesterName,
                            StartDate = e.Course.Semester.StartDate,
                            EndDate = e.Course.Semester.EndDate
                        } : null
                    } : null
                }).ToList()
            };
        }

        public async Task<PagedBo<CourseResponse>?> GetCoursesByStudentAsync(int studentId, QueryRequest query)
        {
            if (!await _repo.GetQueryable().AnyAsync(s => s.StudentId == studentId)) return null;

            var page = query.Page > 0 ? query.Page : 1;
            var size = query.Size > 0 ? query.Size : 10;
            var expandSemester = !string.IsNullOrEmpty(query.Expand) && query.Expand.Contains("semester");

            IQueryable<Enrollment> q = expandSemester
                ? _enrollmentRepo.GetQueryable().Where(e => e.StudentId == studentId)
                    .Include(e => e.Course).ThenInclude(c => c.Semester)
                : _enrollmentRepo.GetQueryable().Where(e => e.StudentId == studentId)
                    .Include(e => e.Course);

            if (!string.IsNullOrEmpty(query.Search))
            {
                var s = query.Search.ToLower();
                q = q.Where(e => e.Course != null && e.Course.CourseName.ToLower().Contains(s));
            }

            q = query.Sort?.ToLower().Trim() switch
            {
                "coursename"  => q.OrderBy(e => e.Course!.CourseName),
                "-coursename" => q.OrderByDescending(e => e.Course!.CourseName),
                _             => q.OrderBy(e => e.Course!.CourseId)
            };

            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();

            return new PagedBo<CourseResponse>
            {
                TotalItems = total,
                Items = items
                    .Where(e => e.Course != null)
                    .Select(e => new CourseResponse
                    {
                        CourseId = e.Course!.CourseId,
                        CourseName = e.Course.CourseName,
                        SemesterId = e.Course.SemesterId,
                        Semester = expandSemester && e.Course.Semester != null ? new SemesterResponse
                        {
                            SemesterId = e.Course.Semester.SemesterId,
                            SemesterName = e.Course.Semester.SemesterName,
                            StartDate = e.Course.Semester.StartDate,
                            EndDate = e.Course.Semester.EndDate
                        } : null
                    }).ToList()
            };
        }

        // BO used internally as intermediate business model
        private StudentBo MapToBo(Student s) => new() { StudentId = s.StudentId, FullName = s.FullName, Email = s.Email, DateOfBirth = s.DateOfBirth };
        private StudentResponse MapToResponse(Student s) => new() { StudentId = s.StudentId, StudentCode = s.StudentCode, FullName = s.FullName, Email = s.Email, DateOfBirth = s.DateOfBirth, PhoneNumber = s.PhoneNumber };
    }
}
