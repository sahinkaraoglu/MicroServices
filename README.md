# MicroServices Project

A simple microservices architecture demonstrating message-based communication using RabbitMQ with .NET 9.

## Architecture

- **API 1**: Message Producer - Sends messages to RabbitMQ queue
- **API 2**: Message Consumer - Listens and processes messages from RabbitMQ
- **RabbitMQ**: Message broker with management interface

## Prerequisites

- Docker & Docker Compose
- .NET 9.0 SDK (for local development)

## Quick Start

Start all services:

```bash
docker-compose up -d
```

## Services

| Service | Port | Description |
|---------|------|-------------|
| API 1 | 8081 | Producer API |
| API 2 | 8080 | Consumer API |
| RabbitMQ | 5672 | AMQP Protocol |
| RabbitMQ Management | 15672 | Web UI (guest/guest) |

## API Endpoints

### API 1

**Health Check**
```
GET http://localhost:8081/hc
```

**Send Message**
```
POST http://localhost:8081/send-message
Content-Type: application/json

{
  "message": "Hello World"
}
```

## How It Works

1. API 1 receives a POST request with a message
2. Message is published to `message_queue` in RabbitMQ
3. API 2 (background service) automatically consumes and processes the message
4. Check API 2 logs to see processed messages

## Development

Build and run locally:

```bash
# API 1
cd Api1/Api1
dotnet run

# API 2
cd Api2/Api2
dotnet run
```

## Environment Variables

- `RabbitMqConnectionString`: RabbitMQ connection URI
- `Api2ServiceUrl`: API 2 base URL (for API 1)
- `ASPNETCORE_ENVIRONMENT`: Development/Production
- `ASPNETCORE_HTTP_PORTS`: HTTP port

## Stopping Services

```bash
docker-compose down
```

