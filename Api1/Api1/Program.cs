using RabbitMQ.Client;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var api2Service = builder.Configuration.GetValue<string>("Api2ServiceUrl");
var rabbitMqConnectionString = builder.Configuration.GetValue<string>("RabbitMqConnectionString");

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/hc", async () =>
{
    return new { status = 200 };
});

app.MapPost("/send-message", async (MessageRequest request) =>
{
    try
    {
        var factory = new ConnectionFactory()
        {
            Uri = new Uri(rabbitMqConnectionString)
        };

        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "message_queue",
            durable: true,
            autoDelete: false,
            exclusive: false,
            arguments: null);

        var message = JsonSerializer.Serialize(request);
        var body = Encoding.UTF8.GetBytes(message);

        await channel.BasicPublishAsync(exchange: "", routingKey: "message_queue", body: body);

        return new { status = "publised" };

    }
    catch (Exception ex)
    {
        return new { status = ex.Message };
    }
});


app.Run();


public record MessageRequest(string Message);