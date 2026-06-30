using Microsoft.EntityFrameworkCore;
using PRN232.Lab3.Common.Models;
using PRN232.Lab3.CourseService.Repositories.Entity;
using PRN232.Lab3.CourseService.Repositories.Interfaces;
using PRN232.Lab3.CourseService.Services.Interfaces;
using PRN232.Lab3.CourseService.Services.Models.Business;
using PRN232.Lab3.CourseService.Services.Models.Request;
using PRN232.Lab3.CourseService.Services.Models.Response;

namespace PRN232.Lab3.CourseService.Services.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _repo;
        public SubjectService(ISubjectRepository repo) => _repo = repo;

        public async Task<PagedBo<SubjectResponse>> GetSubjectsAsync(QueryRequest query)
        {
            var q = _repo.GetQueryable();
            var page = query.Page > 0 ? query.Page : 1;
            var size = query.Size > 0 ? query.Size : 10;

            if (!string.IsNullOrEmpty(query.Search))
            {
                var s = query.Search.ToLower();
                q = q.Where(x => x.SubjectCode.ToLower().Contains(s) || x.SubjectName.ToLower().Contains(s));
            }

            q = query.Sort?.ToLower().Trim() switch
            {
                "subjectcode" => q.OrderBy(x => x.SubjectCode),
                "-subjectcode" => q.OrderByDescending(x => x.SubjectCode),
                "credit" => q.OrderBy(x => x.Credit),
                "-credit" => q.OrderByDescending(x => x.Credit),
                _ => q.OrderBy(x => x.SubjectId)
            };

            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();
            return new PagedBo<SubjectResponse> { Items = items.Select(MapToResponse).ToList(), TotalItems = total };
        }

        public async Task<SubjectResponse?> GetSubjectByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            return e == null ? null : MapToResponse(e);
        }

        public async Task<SubjectResponse> CreateSubjectAsync(CreateSubjectRequest request)
        {
            var entity = new Subject { SubjectCode = request.SubjectCode, SubjectName = request.SubjectName, Credit = request.Credit };
            await _repo.AddAsync(entity);
            return MapToResponse(entity);
        }

        public async Task<SubjectResponse?> UpdateSubjectAsync(int id, UpdateSubjectRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            if (!string.IsNullOrWhiteSpace(request.SubjectCode)) entity.SubjectCode = request.SubjectCode;
            if (!string.IsNullOrWhiteSpace(request.SubjectName)) entity.SubjectName = request.SubjectName;
            if (request.Credit.HasValue && request.Credit.Value > 0) entity.Credit = request.Credit.Value;
            _repo.Update(entity);
            return MapToResponse(entity);
        }

        public async Task<bool> DeleteSubjectAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;
            _repo.Delete(entity);
            return true;
        }

        private static SubjectResponse MapToResponse(Subject s) => new() { SubjectId = s.SubjectId, SubjectCode = s.SubjectCode, SubjectName = s.SubjectName, Credit = s.Credit };
    }
}
