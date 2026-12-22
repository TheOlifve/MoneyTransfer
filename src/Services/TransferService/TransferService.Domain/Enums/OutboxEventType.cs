namespace TransferService.Domain.Enums;

public enum OutboxEventType
{
    TransferCreated,
    TransferCompleted,
    TransferFailed
}