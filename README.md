# MoneyTransfer

## Architecture & Design Patterns

### Microservices Architecture
The system is divided into two independent services: Transfer Service and Processing Service, allowing independent execution and deployment.

### Event-Driven Architecture
Selected for asynchronous communication between services through RabbitMQ, eliminating direct HTTP dependencies between microservices.

### Transactional Outbox Pattern
Implemented to prevent inconsistencies between database persistence and message publication. Transfer records and outgoing events are saved atomically, and a background worker publishes pending events to RabbitMQ.

### Repository Pattern
Used to abstract database operations and separate business logic from the persistence layer.

### Unit of Work Pattern
Used to coordinate database changes across multiple repositories and commit transfer and outbox records within a single transaction.

### Database per Service
Each microservice maintains its own PostgreSQL database to ensure data isolation and independent persistence.

### Layered Architecture
The Transfer Service is separated into API, Application, Domain and Infrastructure layers to maintain separation of concerns.

## Application Flow

1. **Transfer Request** — The client sends a transfer request to the Transfer Service through the Minimal API.

2. **Database Persistence** — The Transfer Service creates a transfer record with `Pending` status and an associated `TransferCreated` event. Both records are saved atomically using the Unit of Work pattern.

3. **Outbox Processing** — A background worker retrieves unpublished events from the Outbox table and publishes them to RabbitMQ.

4. **Message Consumption** — The Processing Service consumes the `TransferCreated` event from the request queue and processes the transfer independently.

5. **Processing Persistence** — The Processing Service saves the processing result in its own PostgreSQL database.

6. **Result Publishing** — The Processing Service publishes a `TransferProcessed` event to RabbitMQ, indicating whether the transfer was successful or failed.

7. **Result Consumption** — The Transfer Service consumes the result event and updates the corresponding transfer status in its database to `Completed` or `Failed`.

8. **Final Status** — The client can retrieve the transfer and check its final processing status through the Transfer Service API.

## RabbitMQ Integration

RabbitMQ is integrated directly through `RabbitMQ.Client` for asynchronous event-driven communication.

The implementation includes topic exchanges, queues, routing keys, bindings, connection management, JSON serialization and manual message acknowledgement.

The system exchanges two events: `TransferCreated` and `TransferProcessed`.

## Background Processing

`BackgroundService` is used for outbox publication and message consumption, allowing these operations to run independently of HTTP requests.

## Persistence

Entity Framework Core with Npgsql is used for PostgreSQL integration, entity mapping, migrations and transactional persistence.

Outbox payloads are stored using PostgreSQL JSONB.

## Technology Stack

- .NET 10 / ASP.NET Core Minimal API
- Entity Framework Core / PostgreSQL
- RabbitMQ / AMQP
- Docker Compose
- OpenAPI / Swagger / Scalar

## NuGet Packages

- `RabbitMQ.Client`
- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.Design`
- `Npgsql.EntityFrameworkCore.PostgreSQL`
- `Microsoft.AspNetCore.OpenApi`
- `Swashbuckle.AspNetCore`
- `Scalar.AspNetCore`
