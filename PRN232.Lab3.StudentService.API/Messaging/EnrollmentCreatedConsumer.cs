using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace PRN232.Lab3.StudentService.API.Messaging
{
    /// <summary>
    /// Subscribes to Course Service's "enrollment.created" event on the "lms.events" topic
    /// exchange and logs receipt — demonstrates asynchronous cross-service messaging via
    /// RabbitMQ, decoupled from the synchronous gRPC call Course Service makes for validation.
    /// </summary>
    public class EnrollmentCreatedConsumer : BackgroundService
    {
        private const string ExchangeName = "lms.events";
        private const string QueueName = "student-service.enrollment-created";

        private readonly IConfiguration _config;
        private readonly ILogger<EnrollmentCreatedConsumer> _logger;
        private IConnection? _connection;
        private IModel? _channel;

        public EnrollmentCreatedConsumer(IConfiguration config, ILogger<EnrollmentCreatedConsumer> logger)
        {
            _config = config;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // RabbitMQ may still be starting when this service boots — retry the connection a
            // few times instead of crashing the whole container.
            for (var attempt = 1; attempt <= 10 && !stoppingToken.IsCancellationRequested; attempt++)
            {
                try
                {
                    var factory = new ConnectionFactory { HostName = _config["RabbitMq:HostName"] ?? "localhost" };
                    _connection = factory.CreateConnection("student-service-consumer");
                    _channel = _connection.CreateModel();
                    _channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: true);
                    _channel.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);
                    _channel.QueueBind(QueueName, ExchangeName, routingKey: "enrollment.created");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "RabbitMQ not ready (attempt {Attempt}/10), retrying in 5s...", attempt);
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
            }

            if (_channel == null)
            {
                _logger.LogWarning("Could not connect to RabbitMQ; enrollment.created events will not be consumed.");
                return;
            }

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += (_, ea) =>
            {
                var payload = Encoding.UTF8.GetString(ea.Body.ToArray());
                _logger.LogInformation("[RabbitMQ] Received enrollment.created: {Payload}", payload);
                _channel.BasicAck(ea.DeliveryTag, multiple: false);
            };
            _channel.BasicConsume(QueueName, autoAck: false, consumer: consumer);

            await Task.Delay(Timeout.Infinite, stoppingToken).ContinueWith(_ => { }, TaskScheduler.Default);
        }

        public override void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
            base.Dispose();
        }
    }
}
