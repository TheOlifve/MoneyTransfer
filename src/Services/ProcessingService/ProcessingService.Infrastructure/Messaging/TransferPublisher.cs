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
        
        var json = Encoding.UTF8.GetString(body.ToArray());

        Console.WriteLine($"_______________________{json}_____________");

        await channel.BasicPublishAsync(
            exchange: RabbitMqInitializer.RequestQueue,
            routingKey: "transfer.processed",
            body: body,
            cancellationToken: ct);
    }
}