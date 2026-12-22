using TransferService.Domain.Entities;
using TransferService.Domain.Enums;

namespace TransferService.Application.Interfaces;

public interface ITransferRepository
{
    public Task AddAsync(TransferEntity transfer);
    public Task<TransferEntity?> GetByIdAsync(Guid id);
    public Task<IReadOnlyList<TransferEntity>> GetAllAsync();
    public Task SetStatusAsync(Guid id, TransferStatus status, string? failureReason);
    public Task SaveChangesAsync();
}