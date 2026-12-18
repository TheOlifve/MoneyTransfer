namespace TransferService.Application.Interfaces;

public interface IOutboxProcessor
{
    public Task ProcessPendingAsync(CancellationToken cancellationToken);
}