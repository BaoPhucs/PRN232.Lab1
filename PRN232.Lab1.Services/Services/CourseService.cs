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
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<CourseBo?> GetCourseByIdAsync(int id, string expand)
        {
            var query = _courseRepository.GetQueryable();

            if (!string.IsNullOrEmpty(expand))
            {
                if (expand.Contains("semester")) query = query.Include(c => c.Semester);
                if (expand.Contains("enrollments")) query = query.Include(c => c.Enrollments).ThenInclude(e => e.Student);
            }

            var course = await query.FirstOrDefaultAsync(c => c.CourseId == id);
            if (course == null) return null;

            return MapToBo(course);
        }

        public async Task<PagedBo<CourseBo>> GetCoursesAsync(QueryBo query)
        {
            var dbQuery = _courseRepository.GetQueryable();

            if (!string.IsNullOrEmpty(query.Search))
            {
                var search = query.Search.ToLower();
                dbQuery = dbQuery.Where(c => c.CourseName.ToLower().Contains(search));
            }

            if (!string.IsNullOrEmpty(query.Expand))
            {
                if (query.Expand.Contains("semester")) dbQuery = dbQuery.Include(c => c.Semester);
                if (query.Expand.Contains("enrollments")) dbQuery = dbQuery.Include(c => c.Enrollments).ThenInclude(e => e.Student);
            }

            if (!string.IsNullOrEmpty(query.Sort))
            {
                var sort = query.Sort.ToLower().Trim();
                if (sort == "coursename") dbQuery = dbQuery.OrderBy(c => c.CourseName);
                else if (sort == "-coursename") dbQuery = dbQuery.OrderByDescending(c => c.CourseName);
                else dbQuery = dbQuery.OrderBy(c => c.CourseId);
            }
            else dbQuery = dbQuery.OrderBy(c => c.CourseId);

            var totalItems = await dbQuery.CountAsync();
            var courses = await dbQuery.Skip((query.Page - 1) * query.Size).Take(query.Size).ToListAsync();

            return new PagedBo<CourseBo>
            {
                Items = courses.Select(MapToBo).ToList(),
                TotalItems = totalItems
            };
        }

        public async Task<CourseBo> CreateCourseAsync(CreateCourseRequest request)
        {
            var entity = new Course
            {
                CourseName = request.CourseName,
                SemesterId = request.SemesterId
            };
            await _courseRepository.AddAsync(entity);
            return MapToBo(entity);
        }

        public async Task<CourseBo?> UpdateCourseAsync(int id, UpdateCourseRequest request)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null) return null;

            if (!string.IsNullOrWhiteSpace(request.CourseName)) course.CourseName = request.CourseName;
            if (request.SemesterId.HasValue && request.SemesterId.Value > 0) course.SemesterId = request.SemesterId.Value;

            _courseRepository.Update(course);
            return MapToBo(course);
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null) return false;
            _courseRepository.Delete(course);
            return true;
        }

        private CourseBo MapToBo(Course c) => new CourseBo
        {
            CourseId = c.CourseId,
            CourseName = c.CourseName,
            SemesterId = c.SemesterId,
            Semester = c.Semester != null ? new SemesterBo
            {
                SemesterId = c.Semester.SemesterId,
                SemesterName = c.Semester.SemesterName,
                StartDate = c.Semester.StartDate,
                EndDate = c.Semester.EndDate
            } : null,
            Enrollments = c.Enrollments?.Select(e => new EnrollmentBo
            {
                EnrollmentId = e.EnrollmentId,
                Status = e.Status,
                StudentId = e.StudentId,
                EnrollDate = e.EnrollDate,
                Student = e.Student != null ? new StudentBo
                {
                    StudentId = e.Student.StudentId,
                    FullName = e.Student.FullName,
                    Email = e.Student.Email,
                    DateOfBirth = e.Student.DateOfBirth
                } : null
            }).ToList()
        };
    }
}
