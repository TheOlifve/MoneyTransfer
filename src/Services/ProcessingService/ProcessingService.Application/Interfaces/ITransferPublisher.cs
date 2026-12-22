using Messaging.Contracts.Processing;

namespace ProcessingService.Application.Interfaces;

public interface ITransferPublisher
{
    Task PublishAsync(
        TransferProcessed message,
        CancellationToken ct);
}