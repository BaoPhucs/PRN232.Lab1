using PRN232.Lab1.Repositories.Entity;
using PRN232.Lab1.Repositories.Interfaces;

namespace PRN232.Lab1.Repositories.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository { public StudentRepository(Lab1DbContext context) : base(context) { } }
    public class CourseRepository : GenericRepository<Course>, ICourseRepository { public CourseRepository(Lab1DbContext context) : base(context) { } }
    public class SemesterRepository : GenericRepository<Semester>, ISemesterRepository { public SemesterRepository(Lab1DbContext context) : base(context) { } }
    public class SubjectRepository : GenericRepository<Subject>, ISubjectRepository { public SubjectRepository(Lab1DbContext context) : base(context) { } }
    public class EnrollmentRepository : GenericRepository<Enrollment>, IEnrollmentRepository { public EnrollmentRepository(Lab1DbContext context) : base(context) { } }
}

