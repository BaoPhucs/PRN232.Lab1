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
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly ICourseRepository _courseRepository;

        public StudentService(IStudentRepository studentRepository, IEnrollmentRepository enrollmentRepository, ICourseRepository courseRepository)
        {
            _studentRepository = studentRepository;
            _enrollmentRepository = enrollmentRepository;
            _courseRepository = courseRepository;
        }

        public async Task<StudentBo?> GetStudentByIdAsync(int id, string expand = "")
        {
            var student = await _studentRepository.GetQueryable()
                .FirstOrDefaultAsync(s => s.StudentId == id);
            if (student == null) return null;

            var bo = MapToBo(student);

            if (!string.IsNullOrEmpty(expand) && expand.Contains("enrollments"))
            {
                var enrollments = await _enrollmentRepository.GetQueryable()
                    .Where(e => e.StudentId == id)
                    .Include(e => e.Course)
                    .ThenInclude(c => c.Semester)
                    .ToListAsync();
                bo.Enrollments = enrollments.Select(e => new EnrollmentBo
                {
                    EnrollmentId = e.EnrollmentId,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate,
                    Status = e.Status,
                    Course = e.Course != null ? new CourseBo
                    {
                        CourseId = e.Course.CourseId,
                        CourseName = e.Course.CourseName,
                        SemesterId = e.Course.SemesterId,
                        Semester = e.Course.Semester != null ? new SemesterBo
                        {
                            SemesterId = e.Course.Semester.SemesterId,
                            SemesterName = e.Course.Semester.SemesterName,
                            StartDate = e.Course.Semester.StartDate,
                            EndDate = e.Course.Semester.EndDate
                        } : null
                    } : null
                }).ToList();
            }

            return bo;
        }

        public async Task<PagedBo<StudentBo>> GetStudentsAsync(QueryBo query)
        {
            var dbQuery = _studentRepository.GetQueryable();

            if (!string.IsNullOrEmpty(query.Search))
            {
                var s = query.Search.ToLower();
                dbQuery = dbQuery.Where(st => st.FullName.ToLower().Contains(s) || st.Email.ToLower().Contains(s));
            }

            if (!string.IsNullOrEmpty(query.Sort))
            {
                var sort = query.Sort.ToLower().Trim();
                if (sort == "fullname") dbQuery = dbQuery.OrderBy(st => st.FullName);
                else if (sort == "-fullname") dbQuery = dbQuery.OrderByDescending(st => st.FullName);
                else dbQuery = dbQuery.OrderBy(st => st.StudentId);
            }
            else dbQuery = dbQuery.OrderBy(st => st.StudentId);

            var total = await dbQuery.CountAsync();
            var list = await dbQuery.Skip((query.Page - 1) * query.Size).Take(query.Size).ToListAsync();

            var result = new PagedBo<StudentBo>
            {
                Items = list.Select(MapToBo).ToList(),
                TotalItems = total
            };

            if (!string.IsNullOrEmpty(query.Expand) && query.Expand.Contains("enrollments"))
            {
                foreach (var bo in result.Items)
                {
                    var enrolls = await _enrollmentRepository.GetQueryable()
                        .Where(e => e.StudentId == bo.StudentId)
                        .Include(e => e.Course)
                        .ThenInclude(c => c.Semester)
                        .ToListAsync();
                    bo.Enrollments = enrolls.Select(e => new EnrollmentBo
                    {
                        EnrollmentId = e.EnrollmentId,
                        StudentId = e.StudentId,
                        CourseId = e.CourseId,
                        EnrollDate = e.EnrollDate,
                        Status = e.Status,
                        Course = e.Course != null ? new CourseBo
                        {
                            CourseId = e.Course.CourseId,
                            CourseName = e.Course.CourseName,
                            SemesterId = e.Course.SemesterId,
                            Semester = e.Course.Semester != null ? new SemesterBo
                            {
                                SemesterId = e.Course.Semester.SemesterId,
                                SemesterName = e.Course.Semester.SemesterName,
                                StartDate = e.Course.Semester.StartDate,
                                EndDate = e.Course.Semester.EndDate
                            } : null
                        } : null
                    }).ToList();
                }
            }

            return result;
        }

        public async Task<StudentBo> CreateStudentAsync(CreateStudentRequest request)
        {
            var entity = new Student
            {
                FullName = request.FullName,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth.ToUniversalTime()
            };
            await _studentRepository.AddAsync(entity);
            return MapToBo(entity);
        }

        public async Task<StudentBo?> UpdateStudentAsync(int id, UpdateStudentRequest request)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null) return null;

            if (!string.IsNullOrWhiteSpace(request.FullName)) student.FullName = request.FullName;
            if (!string.IsNullOrWhiteSpace(request.Email)) student.Email = request.Email;
            if (request.DateOfBirth.HasValue) student.DateOfBirth = request.DateOfBirth.Value.ToUniversalTime();

            _studentRepository.Update(student);
            return MapToBo(student);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null) return false;
            _studentRepository.Delete(student);
            return true;
        }

        private StudentBo MapToBo(Student s) => new StudentBo
        {
            StudentId = s.StudentId,
            FullName = s.FullName,
            Email = s.Email,
            DateOfBirth = s.DateOfBirth
        };
    }
}
