using RabbitMQ.Client;

namespace TransferService.Application.Interfaces;

public interface IConnectionManager
{
    public Task<IChannel> GetChannelAsync();
}