using System.Text;
using System.Text.Json;
using Messaging.Contracts.Processing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using TransferService.Application.Interfaces;
using TransferService.Domain.Enums;

namespace TransferService.Infrastructure.Messaging;

public class TransferResultConsumer : BackgroundService
{
    private readonly IConnectionManager _connectionManager;
    private readonly IServiceScopeFactory _scopeFactory;
    
    public TransferResultConsumer(IConnectionManager connectionManager, 
        IServiceScopeFactory scopeFactory)
    {
        _connectionManager = connectionManager;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        var channel = await _connectionManager.GetChannelAsync();
        
        AsyncEventingBasicConsumer consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                
                var repo = scope.ServiceProvider.GetRequiredService<ITransferRepository>();
                
                var json = Encoding.UTF8.GetString(
                    ea.Body.ToArray());

                Console.WriteLine($"____________________{json}________________________");

                var message = JsonSerializer.
                                  Deserialize<TransferProcessed>(json)
                              ?? throw new JsonException("Invalid message");
                
                Console.WriteLine($"____________________{message.IsSuccessful}________________________");
                await repo.SetStatusAsync(message.TransferId, 
                    message.IsSuccessful ? TransferStatus.Completed : TransferStatus.Failed,
                    message.FailureReason);

                await unitOfWork.SaveChangesAsync(ct);

                await channel.BasicAckAsync(
                    ea.DeliveryTag,
                    multiple: false,
                    cancellationToken: ct);
            }
            catch (Exception)
            {
                await channel.BasicNackAsync(
                    ea.DeliveryTag,
                    multiple: false,
                    requeue: false,
                    cancellationToken: ct);
            }
        };
            
        await channel.BasicConsumeAsync(
            queue: RabbitMqInitializer.ResultQueue,
            autoAck: false,
            consumer: consumer,
            cancellationToken: ct);
        
        await Task.Delay(Timeout.Infinite, ct);

    }
}