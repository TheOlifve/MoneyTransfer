using System.Text.Json;
using Messaging.Contracts.Transfers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProcessingService.Application.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ProcessingService.Infrastructure.Messaging;
public class TransferConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IServiceScopeFactory _scopeFactory;

    public TransferConsumer(
        IConnection connection,
        IServiceScopeFactory scopeFactory)
    {
        _connection = connection;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken ct)
    {
        using var channel = await _connection.CreateChannelAsync(
            cancellationToken: ct);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, args) =>
        {
            try
            {
                var transfer = JsonSerializer.Deserialize<TransferCreated>(
                    args.Body.Span);

                if (transfer is null)
                    throw new InvalidOperationException("Invalid message");

                using var scope = _scopeFactory.CreateScope();

                var processor = scope.ServiceProvider
                    .GetRequiredService<TransferProcessor>();

                await processor.ProcessAsync(transfer, ct);

                await channel.BasicAckAsync(
                    args.DeliveryTag,
                    multiple: false);
            }
            catch (Exception)
            {
                await channel.BasicNackAsync(
                    args.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
        };

        await channel.BasicConsumeAsync(
            queue: "transfer.requests",
            autoAck: false,
            consumer: consumer,
            cancellationToken: ct);

        await Task.Delay(Timeout.Infinite, ct);
    }
}