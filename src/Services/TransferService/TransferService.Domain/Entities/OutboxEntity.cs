using TransferService.Infrastructure.Persistence.Enums;

namespace TransferService.Domain.Entities;
public class OutboxEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid TransferId { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required OutboxEventType EventType { get; init; }
    public required string Payload { get; init; }
    public DateTimeOffset? PublishedAt { get; set; }
}