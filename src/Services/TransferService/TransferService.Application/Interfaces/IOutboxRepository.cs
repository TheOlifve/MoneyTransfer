using TransferService.Domain.Entities;
namespace TransferService.Application.Interfaces;

public interface IOutboxRepository
{
    public Task AddAsync(OutboxEntity outbox);  
    public Task<OutboxEntity?> GetByIdAsync(Guid id);
    public Task<IReadOnlyList<OutboxEntity>> GetAllAsync();
    public Task SetPublishedAtAsync(Guid id, DateTimeOffset publishedAt);
    public Task<IReadOnlyList<OutboxEntity>> GetPendingMessagesAsync();
    public Task SaveChangesAsync();
}