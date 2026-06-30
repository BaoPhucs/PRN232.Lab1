using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace PRN232.Lab3.CourseService.Services.Messaging
{
    /// <summary>
    /// Publishes domain events to the "lms.events" topic exchange. Course Service publishes
    /// "enrollment.created" after a successful enrollment; Student Service consumes it to
    /// demonstrate asynchronous cross-service messaging (e.g. for audit/notification purposes).
    /// </summary>
    public class RabbitMqEventPublisher : IEventPublisher, IDisposable
    {
        private const string ExchangeName = "lms.events";

        private readonly IConnection? _connection;
        private readonly IModel? _channel;
        private readonly ILogger<RabbitMqEventPublisher> _logger;

        public RabbitMqEventPublisher(IConfiguration config, ILogger<RabbitMqEventPublisher> logger)
        {
            _logger = logger;
            try
            {
                var factory = new ConnectionFactory { HostName = config["RabbitMq:HostName"] ?? "localhost" };
                _connection = factory.CreateConnection("course-service-publisher");
                _channel = _connection.CreateModel();
                _channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: true);
            }
            catch (Exception ex)
            {
                // Enrollment must still succeed even if the message broker is unreachable —
                // messaging is a side-effect, not a correctness requirement for the core flow.
                _logger.LogWarning(ex, "Could not connect to RabbitMQ; enrollment events will not be published.");
            }
        }

        public void PublishEnrollmentCreated(EnrollmentCreatedEvent evt)
        {
            if (_channel == null) return;

            try
            {
                var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(evt));
                _channel.BasicPublish(ExchangeName, routingKey: "enrollment.created", basicProperties: null, body: body);
                _logger.LogInformation("[RabbitMQ] Published enrollment.created for EnrollmentId={EnrollmentId}", evt.EnrollmentId);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to publish enrollment.created event.");
            }
        }

        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}
