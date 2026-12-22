using Messaging.Contracts.Processing;
using Messaging.Contracts.Transfers;
using ProcessingService.Application.Interfaces;
using ProcessingService.Domain.Entities;
using ProcessingService.Domain.Enums;

namespace ProcessingService.Application.Services;

public class TransferProcessor
{
    private readonly IProcessingRepository _repository;
    private readonly ITransferPublisher _publisher;

    public TransferProcessor(IProcessingRepository repository,  ITransferPublisher publisher)
    {
        _repository = repository;
        _publisher = publisher;
    }

    public async Task ProcessAsync(TransferCreated transfer, CancellationToken ct)
    {
        var failureReason = GetFailureReason(transfer);
    
        var processing = new ProcessingEntity
        {
            TransferId = transfer.Id,
            Status = failureReason is null
                ? TransferStatus.Completed
                : TransferStatus.Failed,
            FailureReason = failureReason,
            ProcessedAt = DateTimeOffset.UtcNow
        };
    
        await _repository.AddAsync(processing, ct);
    
        var message = new TransferProcessed(
            TransferId: transfer.Id,
            IsSuccessful: failureReason is null,
            FailureReason: failureReason
        );
    
        await _publisher.PublishAsync(message, ct);
    }

    private static string? GetFailureReason(TransferCreated transfer)
    {
        if (string.IsNullOrWhiteSpace(transfer.Sender) || string.IsNullOrWhiteSpace(transfer.Receiver))
            return "Sender and receiver are required.";

        if (string.Equals(transfer.Sender.Trim(), transfer.Receiver.Trim(), StringComparison.Ordinal))
            return "Sender and receiver must be different.";

        if (transfer.Amount <= 0)
            return "Amount must be greater than zero.";

        if (transfer.Amount == 666)
            return "DLQ";

        return null;
    }
}
