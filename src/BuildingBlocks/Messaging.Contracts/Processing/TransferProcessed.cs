namespace Messaging.Contracts.Processing;

public record TransferProcessed(
    Guid TransferId,
    bool IsSuccessful,
    string? FailureReason = null
);