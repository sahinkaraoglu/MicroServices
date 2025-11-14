using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace Api2.Services;

public class MessageQueueConsumer : BackgroundService
{
    private readonly ILogger<MessageQueueConsumer> _logger;
    private readonly IConfiguration _configuration;
    private IConnection? _connection;
    private IModel? _channel;
    private const string QueueName = "message_queue";

    public MessageQueueConsumer(ILogger<MessageQueueConsumer> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            var factory = new ConnectionFactory
            {
                Uri = new Uri(_configuration["RabbitMqConnectionString"]),
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.QueueDeclare(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            _logger.LogInformation("RabbitMQ Consumer başlatıldı. Queue: {QueueName}", QueueName);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var routingKey = ea.RoutingKey;

                _logger.LogInformation("Mesaj alındı. RoutingKey: {RoutingKey}, Mesaj: {Message}", routingKey, message);

                try
                {
                    // Mesajı işle
                    ProcessMessage(message);

                    // Mesajı başarıyla işlendi olarak işaretle
                    _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Mesaj işlenirken hata oluştu: {Message}", message);
                    // Mesajı reddet ve tekrar kuyruğa gönder
                    _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
                }
            };

            _channel.BasicConsume(
                queue: QueueName,
                autoAck: false,
                consumer: consumer);

            // Servis durdurulana kadar bekle
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RabbitMQ Consumer başlatılırken hata oluştu");
        }
    }

    private void ProcessMessage(string message)
    {
        // Mesaj işleme mantığını buraya ekleyebilirsiniz
        _logger.LogInformation("Mesaj işleniyor: {Message}", message);
        Console.WriteLine($"MESSAGE: {message}");
        
        // Örnek: JSON parse, veritabanı işlemi, vb.
    }

    public override void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
        base.Dispose();
    }
}

