using Microsoft.EntityFrameworkCore;
using PRN232.Lab3.Common.Exceptions;
using PRN232.Lab3.Common.Models;
using PRN232.Lab3.CourseService.Repositories.Entity;
using PRN232.Lab3.CourseService.Repositories.Interfaces;
using PRN232.Lab3.CourseService.Services.Grpc;
using PRN232.Lab3.CourseService.Services.Interfaces;
using PRN232.Lab3.CourseService.Services.Messaging;
using PRN232.Lab3.CourseService.Services.Models.Business;
using PRN232.Lab3.CourseService.Services.Models.Request;
using PRN232.Lab3.CourseService.Services.Models.Response;

namespace PRN232.Lab3.CourseService.Services.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _repo;
        private readonly ICourseRepository _courseRepo;
        private readonly IStudentGrpcClient _studentGrpc;
        private readonly IEventPublisher _eventPublisher;

        public EnrollmentService(IEnrollmentRepository repo, ICourseRepository courseRepo, IStudentGrpcClient studentGrpc, IEventPublisher eventPublisher)
        {
            _repo = repo;
            _courseRepo = courseRepo;
            _studentGrpc = studentGrpc;
            _eventPublisher = eventPublisher;
        }

        public async Task<PagedBo<EnrollmentResponse>> GetEnrollmentsAsync(QueryRequest query)
        {
            IQueryable<Enrollment> q = _repo.GetQueryable().Include(e => e.Course);
            var page = query.Page > 0 ? query.Page : 1;
            var size = query.Size > 0 ? query.Size : 10;

            if (!string.IsNullOrEmpty(query.Search))
            {
                var s = query.Search.ToLower();
                q = q.Where(e => e.Status.ToLower().Contains(s) || e.Course.CourseName.ToLower().Contains(s));
            }

            q = query.Sort?.ToLower().Trim() switch
            {
                "enrolldate" => q.OrderBy(e => e.EnrollDate),
                "-enrolldate" => q.OrderByDescending(e => e.EnrollDate),
                "status" => q.OrderBy(e => e.Status),
                "-status" => q.OrderByDescending(e => e.Status),
                _ => q.OrderBy(e => e.EnrollmentId)
            };

            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();

            var responses = new List<EnrollmentResponse>();
            foreach (var e in items)
                responses.Add(await MapToResponseAsync(e, query.Expand));

            return new PagedBo<EnrollmentResponse> { Items = responses, TotalItems = total };
        }

        public async Task<EnrollmentResponse?> GetEnrollmentByIdAsync(int id, string expand)
        {
            var q = _repo.GetQueryable();
            if (!string.IsNullOrEmpty(expand) && expand.Contains("course")) q = q.Include(e => e.Course);
            var entity = await q.FirstOrDefaultAsync(e => e.EnrollmentId == id);
            return entity == null ? null : await MapToResponseAsync(entity, expand);
        }

        /// <summary>
        /// Enroll Student into Course business flow: verifies the student exists via gRPC call
        /// to Student Service before writing the Enrollment row — enrollment is only allowed for
        /// valid students.
        /// </summary>
        public async Task<EnrollmentResponse> CreateEnrollmentAsync(CreateEnrollmentRequest request)
        {
            var studentExists = await _studentGrpc.StudentExistsAsync(request.StudentId);
            if (!studentExists)
                throw new NotFoundException($"Student {request.StudentId} not found");

            var courseExists = await _courseRepo.GetQueryable().AnyAsync(c => c.CourseId == request.CourseId);
            if (!courseExists)
                throw new NotFoundException($"Course {request.CourseId} not found");

            var entity = new Enrollment
            {
                StudentId = request.StudentId,
                CourseId = request.CourseId,
                EnrollDate = request.EnrollDate.ToUniversalTime(),
                Status = request.Status
            };
            await _repo.AddAsync(entity);

            _eventPublisher.PublishEnrollmentCreated(new EnrollmentCreatedEvent(
                entity.EnrollmentId, entity.StudentId, entity.CourseId, entity.EnrollDate, entity.Status));

            return await MapToResponseAsync(entity, "");
        }

        public async Task<EnrollmentResponse?> UpdateEnrollmentAsync(int id, UpdateEnrollmentRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            if (request.EnrollDate.HasValue) entity.EnrollDate = request.EnrollDate.Value.ToUniversalTime();
            if (!string.IsNullOrWhiteSpace(request.Status)) entity.Status = request.Status;
            _repo.Update(entity);
            return await MapToResponseAsync(entity, "");
        }

        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;
            _repo.Delete(entity);
            return true;
        }

        private async Task<EnrollmentResponse> MapToResponseAsync(Enrollment e, string? expand)
        {
            StudentResponse? student = null;
            if (!string.IsNullOrEmpty(expand) && expand.Contains("student"))
            {
                var info = await _studentGrpc.GetStudentAsync(e.StudentId);
                if (info != null)
                    student = new StudentResponse { StudentId = info.StudentId, StudentCode = info.StudentCode, FullName = info.FullName, Email = info.Email, PhoneNumber = info.PhoneNumber };
            }

            return new EnrollmentResponse
            {
                EnrollmentId = e.EnrollmentId,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                EnrollDate = e.EnrollDate,
                Status = e.Status,
                Student = student,
                Course = !string.IsNullOrEmpty(expand) && expand.Contains("course") && e.Course != null
                    ? new CourseResponse { CourseId = e.Course.CourseId, CourseName = e.Course.CourseName, SemesterId = e.Course.SemesterId }
                    : null
            };
        }
    }
}
