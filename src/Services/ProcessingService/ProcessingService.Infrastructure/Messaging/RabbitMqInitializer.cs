using RabbitMQ.Client;

namespace ProcessingService.Infrastructure.Messaging;

public static class RabbitMqInitializer
{
    public const string Exchange = "transfer.exchange";
    public const string RequestQueue = "transfer";
    public const string DeadLetterQueue = "transfer.dead-letter";
    public const string CompletedKey = "transfer.completed";
    public const string FailedKey = "transfer.failed";

    private const string ResultQueue = "transfer.results";

    public static async Task InitializeAsync(IChannel channel, CancellationToken ct)
    {
        await channel.ExchangeDeclareAsync(
            exchange: Exchange,
            type: ExchangeType.Topic,
            durable: true,
            cancellationToken: ct);

        await channel.QueueDeclareAsync(
            queue: RequestQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: ct);

        await channel.QueueBindAsync(
            queue: RequestQueue,
            exchange: Exchange,
            routingKey: "transfer.created",
            cancellationToken: ct);

        await channel.QueueDeclareAsync(
            queue: ResultQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: ct);

        await channel.QueueBindAsync(
            queue: ResultQueue,
            exchange: Exchange,
            routingKey: CompletedKey,
            cancellationToken: ct);

        await channel.QueueBindAsync(
            queue: ResultQueue,
            exchange: Exchange,
            routingKey: FailedKey,
            cancellationToken: ct);

        await channel.QueueDeclareAsync(
            queue: DeadLetterQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: ct);
    }
}
