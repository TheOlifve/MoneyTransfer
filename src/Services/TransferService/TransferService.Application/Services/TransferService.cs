using System.Text.Json;
using TransferService.Application.Interfaces;
using TransferService.Domain.Entities;
using TransferService.Domain.Enums;
using TransferService.Infrastructure.Persistence.Enums;

namespace TransferService.Application.Services;

public class TransferService: ITransferService
{
    private readonly ITransferRepository _transferRepository;
    private readonly IOutboxRepository _outboxRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TransferService(
        ITransferRepository transferRepository,
        IOutboxRepository outboxRepository,
        IUnitOfWork unitOfWork)
    {
        _transferRepository = transferRepository;
        _outboxRepository = outboxRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task CreateAsync(TransferEntity transfer)
    {
         await _transferRepository.AddAsync(transfer);

         var outboxMessage = new OutboxEntity()
         {
             TransferId = transfer.Id,
             CreatedAt = transfer.CreatedAt,
             EventType = OutboxEventType.TransferCreated,
             Payload = JsonSerializer.Serialize(transfer)
         };
         
         await _outboxRepository.AddAsync(outboxMessage);
         await _unitOfWork.SaveChangesAsync();
    }

    public async Task<TransferEntity?> GetByIdAsync(Guid id)
    {
        return await _transferRepository.GetByIdAsync(id);
    }

    public async Task<IReadOnlyList<TransferEntity>> GetAllAsync()
    {
        return await _transferRepository.GetAllAsync();
    }
}