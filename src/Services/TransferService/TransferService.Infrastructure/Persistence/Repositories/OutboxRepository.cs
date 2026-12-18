using Microsoft.EntityFrameworkCore;
using TransferService.Application.Interfaces;
using TransferService.Domain.Entities;
using TransferService.Infrastructure.Persistence.Enums;

namespace TransferService.Infrastructure.Persistence.Repositories;

public class OutboxRepository: IOutboxRepository
{
    private ApplicationDbContext _context;
    
    public OutboxRepository(ApplicationDbContext dbContext)
    {
        _context = dbContext;
    }

    public async Task AddAsync(OutboxEntity outbox)
    {
        await _context.Outbox.AddAsync(outbox);
    }

    public async Task<OutboxEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Outbox.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IReadOnlyList<OutboxEntity>> GetAllAsync()
    {
        return await _context.Outbox.ToListAsync();
    }

    public async Task SetPublishedAtAsync(Guid id, DateTimeOffset publishedAt)
    {
        var entity = await _context.Outbox.FirstOrDefaultAsync(x => x.Id == id);

        if (entity == null)
        {
            throw new Exception($"Outbox with id {id} not found");
        }
        entity.PublishedAt = publishedAt;
    }

    public async Task<IReadOnlyList<OutboxEntity>> GetPendingMessagesAsync()
    {
        return await _context.Outbox.Where(x => x.EventType == OutboxEventType.TransferCreated).ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}