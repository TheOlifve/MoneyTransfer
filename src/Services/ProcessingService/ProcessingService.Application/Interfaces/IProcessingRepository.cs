using ProcessingService.Domain.Entities;

namespace ProcessingService.Application.Interfaces;

public interface IProcessingRepository
{
    Task AddAsync(ProcessingEntity processing, CancellationToken ct);
}
