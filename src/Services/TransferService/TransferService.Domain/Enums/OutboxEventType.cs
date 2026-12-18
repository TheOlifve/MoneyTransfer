namespace TransferService.Infrastructure.Persistence.Enums;

public enum OutboxEventType
{
    TransferCreated,
    TransferCompleted,
    TransferFailed
}