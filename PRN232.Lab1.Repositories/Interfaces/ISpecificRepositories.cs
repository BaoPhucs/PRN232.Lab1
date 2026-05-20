using PRN232.Lab1.Repositories.Entity;

namespace PRN232.Lab1.Repositories.Interfaces
{
    public interface IStudentRepository : IGenericRepository<Student> { }
    public interface ICourseRepository : IGenericRepository<Course> { }
    public interface ISemesterRepository : IGenericRepository<Semester> { }
    public interface ISubjectRepository : IGenericRepository<Subject> { }
    public interface IEnrollmentRepository : IGenericRepository<Enrollment> { }
}

