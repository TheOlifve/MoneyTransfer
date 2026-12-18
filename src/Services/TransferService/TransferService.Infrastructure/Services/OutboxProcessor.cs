using RabbitMQ.Client;
using TransferService.Application.Interfaces;
using TransferService.Infrastructure.Persistence;

namespace TransferService.Infrastructure.Services;

public class OutboxProcessor: IOutboxProcessor
{
    private IOutboxRepository _outboxRepository;
    private IUnitOfWork _unitOfWork;
    private IMessagePublisher _publisher;

    public OutboxProcessor(IOutboxRepository outboxRepository,
        IUnitOfWork unitOfWork,
        IMessagePublisher publisher)
    {
        _outboxRepository = outboxRepository;
        _unitOfWork = unitOfWork;
        _publisher = publisher;
    }

    public async Task ProcessPendingAsync(CancellationToken ct)
    {
        var messages = await _outboxRepository.GetPendingMessagesAsync();

        foreach (var message in messages)
        {
            await _publisher.PublishAsync(message, ct);
            await _outboxRepository.SetPublishedAtAsync(message.Id, DateTimeOffset.UtcNow);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}