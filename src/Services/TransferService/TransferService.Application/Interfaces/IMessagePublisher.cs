using TransferService.Domain.Entities;

namespace TransferService.Application.Interfaces;

public interface IMessagePublisher
{
        Task PublishAsync(
            OutboxEntity  message,
            CancellationToken cancellationToken);
}
