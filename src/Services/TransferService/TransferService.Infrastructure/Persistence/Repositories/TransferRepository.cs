using Microsoft.EntityFrameworkCore;
using TransferService.Application.Interfaces;
using TransferService.Domain.Entities;
using TransferService.Domain.Enums;

namespace TransferService.Infrastructure.Persistence.Repositories;

public class TransferRepository:ITransferRepository
{
    private readonly ApplicationDbContext _context;

    public TransferRepository(ApplicationDbContext dbContext)
    {
        _context = dbContext;
    }

    public async Task AddAsync(TransferEntity transfer)
    {
       await _context.Transfers.AddAsync(transfer);
    }

    public async Task<TransferEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Transfers.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IReadOnlyList<TransferEntity>> GetAllAsync()
    {
        return await _context.Transfers.ToListAsync();
    }

    public async Task SetStatusAsync(Guid id, TransferStatus status, string? failureReason = null)
    {
        var transfer = await GetByIdAsync(id);

        if (transfer == null)
            throw new Exception("Transfer not found");
        
        transfer.Status = status;
        transfer.FailureReason = failureReason;
    }
    
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}