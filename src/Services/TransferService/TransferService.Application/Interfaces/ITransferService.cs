using TransferService.Domain.Entities;
using TransferService.Domain.Enums;

namespace TransferService.Application.Interfaces;

public interface ITransferService
{
    Task CreateAsync(TransferEntity transfer);

    Task<TransferEntity?> GetByIdAsync(Guid id);

    Task<IReadOnlyList<TransferEntity>> GetAllAsync();
}