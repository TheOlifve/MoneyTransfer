using System.Text;
using System.Text.Json;
using Messaging.Contracts.Processing;
using Messaging.Contracts.Transfers;
using ProcessingService.Application.Interfaces;
using ProcessingService.Infrastructure.Messaging;
using RabbitMQ.Client;

public class TransferPublisher : ITransferPublisher
{
    private readonly IConnection _connection;

    public TransferPublisher(IConnection connection)
    {
        _connection = connection;
    }

    public async Task PublishAsync(
        TransferProcessed message,
        CancellationToken ct)
    {
        using var channel = await _connection.CreateChannelAsync(
            cancellationToken: ct);

        var body = JsonSerializer.SerializeToUtf8Bytes(message);

        await channel.BasicPublishAsync(
            exchange: RabbitMqInitializer.ResultExchange,
            routingKey: "transfer.processed",
            body: body,
            cancellationToken: ct);
    }
}