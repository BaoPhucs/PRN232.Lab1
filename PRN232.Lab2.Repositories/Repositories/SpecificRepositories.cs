using PRN232.Lab2.Repositories.Entity;
using PRN232.Lab2.Repositories.Interfaces;

namespace PRN232.Lab2.Repositories.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository { public StudentRepository(Lab2DbContext context) : base(context) { } }
    public class CourseRepository : GenericRepository<Course>, ICourseRepository { public CourseRepository(Lab2DbContext context) : base(context) { } }
    public class SemesterRepository : GenericRepository<Semester>, ISemesterRepository { public SemesterRepository(Lab2DbContext context) : base(context) { } }
    public class SubjectRepository : GenericRepository<Subject>, ISubjectRepository { public SubjectRepository(Lab2DbContext context) : base(context) { } }
    public class EnrollmentRepository : GenericRepository<Enrollment>, IEnrollmentRepository { public EnrollmentRepository(Lab2DbContext context) : base(context) { } }
}

