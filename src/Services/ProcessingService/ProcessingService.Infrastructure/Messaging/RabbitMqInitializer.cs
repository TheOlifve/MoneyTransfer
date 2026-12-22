using RabbitMQ.Client;

namespace ProcessingService.Infrastructure.Messaging;

public static class RabbitMqInitializer
{
    public const string RequestExchange = "transfer.exchange";
    public const string RequestQueue = "transfer.requests";
    public const string RequestKey = "transfer.created";

    public const string ResultExchange = "transfer.result.exchange";
    public const string ResultQueue = "transfer.results";
    public const string ResultKey = "transfer.processed";

    public const string DeadLetterExchange = "transfer.results.dlx";
    public const string DeadLetterQueue = "transfer.results.dlq";
    public const string DeadLetterKey = "transfer.failed";

    public static async Task InitializeAsync(
        IChannel channel, CancellationToken ct)
    {
        await channel.ExchangeDeclareAsync(
            exchange: RequestExchange,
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
            exchange: RequestExchange,
            routingKey: RequestKey,
            cancellationToken: ct);
        
        await channel.ExchangeDeclareAsync(
            exchange: ResultExchange,
            type: ExchangeType.Topic,
            durable: true,
            cancellationToken: ct);

        await channel.QueueDeclareAsync(
            queue: ResultQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = DeadLetterExchange,
                ["x-dead-letter-routing-key"] = DeadLetterKey
            },
            cancellationToken: ct);

        await channel.QueueBindAsync(
            queue: ResultQueue,
            exchange: ResultExchange,
            routingKey: ResultKey,
            cancellationToken: ct);

        await channel.ExchangeDeclareAsync(
            exchange: DeadLetterExchange,
            type: ExchangeType.Direct,
            durable: true,
            cancellationToken: ct);

        await channel.QueueDeclareAsync(
            queue: DeadLetterQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: ct);

        await channel.QueueBindAsync(
            queue: DeadLetterQueue,
            exchange: DeadLetterExchange,
            routingKey: DeadLetterKey,
            cancellationToken: ct);
    }
}