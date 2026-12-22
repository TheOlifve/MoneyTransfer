using TransferService.Domain.Enums;

namespace TransferService.Domain.Entities;

public class TransferEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Sender { get; init; }
    public required string Receiver { get; init; }
    public required decimal Amount { get; init; }
    public TransferStatus Status { get; set; } = TransferStatus.Pending;
    public required DateTimeOffset CreatedAt { get; init; }
    public string? FailureReason { get; set; }
}