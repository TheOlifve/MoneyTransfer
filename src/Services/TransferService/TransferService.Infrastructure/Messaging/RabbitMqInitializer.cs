using RabbitMQ.Client;
using TransferService.Application.Interfaces;

namespace TransferService.Infrastructure.Messaging;

public class RabbitMqInitializer
{
    private readonly IConnectionManager _connectionManager;

    public RabbitMqInitializer(IConnectionManager connectionManager)
    {
        _connectionManager = connectionManager;
    }

    public async Task InitializeAsync()
    {
        var channel = await _connectionManager.GetChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: "transfer.exchange",
            type: ExchangeType.Topic,
            durable: true);

        await channel.QueueDeclareAsync(
            queue: "transfer",
            durable: true,
            exclusive: false,
            autoDelete: false);

        await channel.QueueBindAsync(
            queue: "transfer",
            exchange: "transfer.exchange",
            routingKey: "transfer.created");
    }
}