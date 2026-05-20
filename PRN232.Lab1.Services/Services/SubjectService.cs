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
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectService(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        public async Task<SubjectBo?> GetSubjectByIdAsync(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);
            if (subject == null) return null;
            return MapToBo(subject);
        }

        public async Task<PagedBo<SubjectBo>> GetSubjectsAsync(QueryBo query)
        {
            var dbQuery = _subjectRepository.GetQueryable();

            if (!string.IsNullOrEmpty(query.Search))
            {
                var search = query.Search.ToLower();
                dbQuery = dbQuery.Where(s => s.SubjectCode.ToLower().Contains(search) || s.SubjectName.ToLower().Contains(search));
            }

            if (!string.IsNullOrEmpty(query.Sort))
            {
                var sort = query.Sort.ToLower().Trim();
                if (sort == "subjectcode") dbQuery = dbQuery.OrderBy(s => s.SubjectCode);
                else if (sort == "-subjectcode") dbQuery = dbQuery.OrderByDescending(s => s.SubjectCode);
                else if (sort == "credit") dbQuery = dbQuery.OrderBy(s => s.Credit);
                else if (sort == "-credit") dbQuery = dbQuery.OrderByDescending(s => s.Credit);
                else dbQuery = dbQuery.OrderBy(s => s.SubjectId);
            }
            else dbQuery = dbQuery.OrderBy(s => s.SubjectId);

            var totalItems = await dbQuery.CountAsync();
            var subjects = await dbQuery.Skip((query.Page - 1) * query.Size).Take(query.Size).ToListAsync();

            return new PagedBo<SubjectBo>
            {
                Items = subjects.Select(MapToBo).ToList(),
                TotalItems = totalItems
            };
        }

        public async Task<SubjectBo> CreateSubjectAsync(CreateSubjectRequest request)
        {
            var entity = new Subject
            {
                SubjectCode = request.SubjectCode,
                SubjectName = request.SubjectName,
                Credit = request.Credit
            };
            await _subjectRepository.AddAsync(entity);
            return MapToBo(entity);
        }

        public async Task<SubjectBo?> UpdateSubjectAsync(int id, UpdateSubjectRequest request)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);
            if (subject == null) return null;

            if (!string.IsNullOrWhiteSpace(request.SubjectCode)) subject.SubjectCode = request.SubjectCode;
            if (!string.IsNullOrWhiteSpace(request.SubjectName)) subject.SubjectName = request.SubjectName;
            if (request.Credit.HasValue && request.Credit.Value > 0) subject.Credit = request.Credit.Value;

            _subjectRepository.Update(subject);
            return MapToBo(subject);
        }

        public async Task<bool> DeleteSubjectAsync(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);
            if (subject == null) return false;
            _subjectRepository.Delete(subject);
            return true;
        }

        private SubjectBo MapToBo(Subject s) => new SubjectBo
        {
            SubjectId = s.SubjectId,
            SubjectCode = s.SubjectCode,
            SubjectName = s.SubjectName,
            Credit = s.Credit
        };
    }
}
