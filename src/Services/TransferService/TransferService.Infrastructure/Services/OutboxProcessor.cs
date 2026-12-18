using TransferService.Application.Interfaces;
using TransferService.Infrastructure.Persistence;

namespace TransferService.Infrastructure.Services;

public class OutboxProcessor: IOutboxProcessor
{
    private IOutboxRepository _outboxRepository;

    public OutboxProcessor(IOutboxRepository outboxRepository)
    {
        _outboxRepository = outboxRepository;
    }

    public async Task ProcessPendingAsync(CancellationToken cancellationToken)
    {
        var messages = await _outboxRepository.GetPendingMessagesAsync();

        foreach (var message in messages)
        {
            
        }
    }
}