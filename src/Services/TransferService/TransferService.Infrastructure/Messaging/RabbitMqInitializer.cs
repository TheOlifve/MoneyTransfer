using RabbitMQ.Client;
using TransferService.Application.Interfaces;

namespace TransferService.Infrastructure.Messaging;

public class RabbitMqInitializer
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

    private readonly IConnectionManager _connectionManager;

    public RabbitMqInitializer(IConnectionManager connectionManager)
    {
        _connectionManager = connectionManager;
    }

    public async Task InitializeAsync()
    {
        var channel = await _connectionManager.GetChannelAsync();

        // incoming transfers
        await channel.ExchangeDeclareAsync(
            exchange: RequestExchange,
            type: ExchangeType.Topic,
            durable: true);

        await channel.QueueDeclareAsync(
            queue: RequestQueue,
            durable: true,
            exclusive: false,
            autoDelete: false);

        await channel.QueueBindAsync(
            queue: RequestQueue,
            exchange: RequestExchange,
            routingKey: RequestKey);

        // processed transfers
        await channel.ExchangeDeclareAsync(
            exchange: ResultExchange,
            type: ExchangeType.Topic,
            durable: true);

        await channel.QueueDeclareAsync(
            queue: ResultQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = DeadLetterExchange,
                ["x-dead-letter-routing-key"] = DeadLetterKey
            });

        await channel.QueueBindAsync(
            queue: ResultQueue,
            exchange: ResultExchange,
            routingKey: ResultKey);

        // dead letter
        await channel.ExchangeDeclareAsync(
            exchange: DeadLetterExchange,
            type: ExchangeType.Direct,
            durable: true);

        await channel.QueueDeclareAsync(
            queue: DeadLetterQueue,
            durable: true,
            exclusive: false,
            autoDelete: false);

        await channel.QueueBindAsync(
            queue: DeadLetterQueue,
            exchange: DeadLetterExchange,
            routingKey: DeadLetterKey);
    }
}