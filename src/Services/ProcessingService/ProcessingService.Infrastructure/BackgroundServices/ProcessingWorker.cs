using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProcessingService.Application.Contracts;
using ProcessingService.Application.Services;
using ProcessingService.Domain.Enums;
using ProcessingService.Infrastructure.Messaging;
using ProcessingService.Infrastructure.Persistence;
using RabbitMQ.Client;

namespace ProcessingService.Infrastructure.BackgroundServices;

public class ProcessingWorker : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        RespectRequiredConstructorParameters = true
    };

    private readonly RabbitMqConnectionFactory _connectionFactory;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ProcessingWorker> _logger;

    public ProcessingWorker(
        RabbitMqConnectionFactory connectionFactory,
        IServiceScopeFactory scopeFactory,
        ILogger<ProcessingWorker> logger)
    {
        _connectionFactory = connectionFactory;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await ProcessTransfersAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing transfers");
                await Task.Delay(TimeSpan.FromSeconds(5), ct);
            }
        }
    }

    private async Task ProcessTransfersAsync(CancellationToken ct)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync(ct);
        await using var channel = await connection.CreateChannelAsync(new CreateChannelOptions(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true), ct);

        await RabbitMqInitializer.InitializeAsync(channel, ct);

        while (!ct.IsCancellationRequested)
        {
            var request = await channel.BasicGetAsync(RabbitMqInitializer.RequestQueue, autoAck: false, ct);

            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                if (request is not null)
                {
                    var processor = scope.ServiceProvider.GetRequiredService<TransferProcessor>();
                    await ProcessRequestAsync(channel, request, processor, ct);
                }

                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await PublishPendingAsync(channel, context, ct);
            }

            if (request is null)
                await Task.Delay(TimeSpan.FromSeconds(1), ct);
        }
    }

    private async Task ProcessRequestAsync(
        IChannel channel, BasicGetResult request, TransferProcessor processor, CancellationToken ct)
    {
        try
        {
            var transfer = JsonSerializer.Deserialize<TransferCreated>(request.Body.Span, JsonOptions);

            if (transfer is null || transfer.Id == Guid.Empty)
                throw new JsonException("Transfer ID is required.");

            await processor.ProcessAsync(transfer, ct);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Moving invalid transfer request to the dead-letter queue");
            var properties = new BasicProperties(request.BasicProperties) { Persistent = true };

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: RabbitMqInitializer.DeadLetterQueue,
                mandatory: true,
                basicProperties: properties,
                body: request.Body,
                cancellationToken: ct);
        }

        await channel.BasicAckAsync(request.DeliveryTag, multiple: false, cancellationToken: ct);
    }

    private static async Task PublishPendingAsync(IChannel channel, ApplicationDbContext context, CancellationToken ct)
    {
        var transfers = await context.Transfers
            .Where(x => x.PublishedAt == null)
            .OrderBy(x => x.ProcessedAt)
            .Take(100)
            .ToListAsync(ct);

        foreach (var transfer in transfers)
        {
            var routingKey = transfer.Status == TransferStatus.Completed
                ? RabbitMqInitializer.CompletedKey
                : RabbitMqInitializer.FailedKey;

            var body = JsonSerializer.SerializeToUtf8Bytes(new
            {
                transfer.TransferId,
                transfer.Status,
                transfer.FailureReason,
                transfer.ProcessedAt
            });

            var properties = new BasicProperties
            {
                Persistent = true,
                ContentType = "application/json",
                MessageId = transfer.TransferId.ToString()
            };

            await channel.BasicPublishAsync(
                exchange: RabbitMqInitializer.Exchange,
                routingKey: routingKey,
                mandatory: true,
                basicProperties: properties,
                body: body,
                cancellationToken: ct);

            transfer.PublishedAt = DateTimeOffset.UtcNow;
            await context.SaveChangesAsync(ct);
        }
    }
}
