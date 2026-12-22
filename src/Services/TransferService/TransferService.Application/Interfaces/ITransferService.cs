using TransferService.Domain.Entities;

namespace TransferService.Application.Interfaces;

public interface ITransferService
{
    Task CreateAsync(TransferEntity transfer);

    Task<TransferEntity?> GetByIdAsync(Guid id);

    Task<IReadOnlyList<TransferEntity>> GetAllAsync();
}