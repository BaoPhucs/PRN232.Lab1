using PRN232.Lab2.Repositories.Entity;

namespace PRN232.Lab2.Repositories.Interfaces
{
    public interface IStudentRepository : IGenericRepository<Student> { }
    public interface ICourseRepository : IGenericRepository<Course> { }
    public interface ISemesterRepository : IGenericRepository<Semester> { }
    public interface ISubjectRepository : IGenericRepository<Subject> { }
    public interface IEnrollmentRepository : IGenericRepository<Enrollment> { }

    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByIdAsync(int id);
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
        Task AddRefreshTokenAsync(RefreshToken refreshToken);
        Task RevokeRefreshTokenAsync(string token);
        Task SaveChangesAsync();
    }
}

