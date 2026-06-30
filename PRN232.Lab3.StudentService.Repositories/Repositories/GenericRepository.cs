using Microsoft.EntityFrameworkCore;
using PRN232.Lab3.StudentService.Repositories.Interfaces;

namespace PRN232.Lab3.StudentService.Repositories.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly StudentDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(StudentDbContext context)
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

    public class StudentRepository : GenericRepository<Entity.Student>, IStudentRepository
    {
        public StudentRepository(StudentDbContext context) : base(context) { }
    }
}
