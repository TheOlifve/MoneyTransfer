using ProcessingService.Domain.Enums;

namespace ProcessingService.Domain.Entities;

public class ProcessingEntity
{
    public required Guid TransferId { get; init; }
    public required TransferStatus Status { get; init; }
    public string? FailureReason { get; init; }
    public required DateTimeOffset ProcessedAt { get; init; }
    public DateTimeOffset? PublishedAt { get; set; }
}
