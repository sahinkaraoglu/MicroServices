using Api2.Services;

var builder = WebApplication.CreateBuilder(args);

// RabbitMQ Consumer servisini ekle
builder.Services.AddHostedService<MessageQueueConsumer>();

var app = builder.Build();

app.UseHttpsRedirection();

app.Run();
