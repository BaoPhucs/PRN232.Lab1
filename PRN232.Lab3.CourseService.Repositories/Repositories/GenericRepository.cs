using Microsoft.EntityFrameworkCore;
using PRN232.Lab3.CourseService.Repositories.Interfaces;

namespace PRN232.Lab3.CourseService.Repositories.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly CourseDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(CourseDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public IQueryable<T> GetQueryable() => _dbSet.AsQueryable();

        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public async Task<T> GetByIdAsync(int id) => (await _dbSet.FindAsync(id))!;

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
            _context.SaveChanges();
        }
    }

    public class CourseRepository : GenericRepository<Entity.Course>, ICourseRepository
    {
        public CourseRepository(CourseDbContext context) : base(context) { }
    }

    public class SemesterRepository : GenericRepository<Entity.Semester>, ISemesterRepository
    {
        public SemesterRepository(CourseDbContext context) : base(context) { }
    }

    public class SubjectRepository : GenericRepository<Entity.Subject>, ISubjectRepository
    {
        public SubjectRepository(CourseDbContext context) : base(context) { }
    }

    public class EnrollmentRepository : GenericRepository<Entity.Enrollment>, IEnrollmentRepository
    {
        public EnrollmentRepository(CourseDbContext context) : base(context) { }
    }
}
