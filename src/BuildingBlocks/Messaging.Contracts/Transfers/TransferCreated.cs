namespace Messaging.Contracts.Transfers;

public record TransferCreated(
    Guid Id,
    string? Sender,
    string? Receiver,
    decimal Amount
);