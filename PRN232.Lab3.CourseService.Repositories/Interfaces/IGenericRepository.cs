namespace PRN232.Lab3.CourseService.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        IQueryable<T> GetQueryable();
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }

    public interface ICourseRepository : IGenericRepository<Entity.Course> { }
    public interface ISemesterRepository : IGenericRepository<Entity.Semester> { }
    public interface ISubjectRepository : IGenericRepository<Entity.Subject> { }
    public interface IEnrollmentRepository : IGenericRepository<Entity.Enrollment> { }
}
