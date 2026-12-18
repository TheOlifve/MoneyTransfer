using System.Text;
using RabbitMQ.Client;
using TransferService.Application.Interfaces;
using TransferService.Domain.Entities;

namespace TransferService.Infrastructure.Messaging;

public class RabbitMqPublisher: IMessagePublisher
{
    private IConnectionManager _connectionManager;

    public RabbitMqPublisher(IConnectionManager connectionManager)
    {
        _connectionManager = connectionManager;
    }
    public async Task PublishAsync(OutboxEntity message, CancellationToken cancellationToken)
    {
        IChannel channel = await _connectionManager.GetChannelAsync();
        
        var body = Encoding.UTF8.GetBytes(message.Payload);

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json"
        };

        await channel.BasicPublishAsync(
            exchange: "transfer.exchange",
            routingKey: "transfer.created",
            mandatory: true,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken);
    }
}