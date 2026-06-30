using Microsoft.EntityFrameworkCore;
using PRN232.Lab3.Common.Models;
using PRN232.Lab3.StudentService.Repositories.Entity;
using PRN232.Lab3.StudentService.Repositories.Interfaces;
using PRN232.Lab3.StudentService.Services.Interfaces;
using PRN232.Lab3.StudentService.Services.Models.Business;
using PRN232.Lab3.StudentService.Services.Models.Request;
using PRN232.Lab3.StudentService.Services.Models.Response;

namespace PRN232.Lab3.StudentService.Services.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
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
                "fullname" => q.OrderBy(x => x.FullName),
                "-fullname" => q.OrderByDescending(x => x.FullName),
                _ => q.OrderBy(x => x.StudentId)
            };

            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();
            return new PagedBo<StudentResponse> { Items = items.Select(MapToResponse).ToList(), TotalItems = total };
        }

        public async Task<StudentResponse?> GetStudentByIdAsync(int id)
        {
            var entity = await _repo.GetQueryable().FirstOrDefaultAsync(s => s.StudentId == id);
            return entity == null ? null : MapToResponse(entity);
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

        public async Task<bool> ExistsAsync(int id)
            => await _repo.GetQueryable().AnyAsync(s => s.StudentId == id);

        private static StudentResponse MapToResponse(Student s) => new()
        {
            StudentId = s.StudentId,
            StudentCode = s.StudentCode,
            FullName = s.FullName,
            Email = s.Email,
            DateOfBirth = s.DateOfBirth,
            PhoneNumber = s.PhoneNumber
        };
    }
}
