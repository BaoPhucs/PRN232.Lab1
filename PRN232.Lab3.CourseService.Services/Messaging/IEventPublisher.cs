namespace PRN232.Lab3.CourseService.Services.Messaging
{
    public record EnrollmentCreatedEvent(int EnrollmentId, int StudentId, int CourseId, DateTime EnrollDate, string Status);

    public interface IEventPublisher
    {
        void PublishEnrollmentCreated(EnrollmentCreatedEvent evt);
    }
}
