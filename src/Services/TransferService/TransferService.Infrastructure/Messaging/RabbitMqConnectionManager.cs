using RabbitMQ.Client;
using TransferService.Application.Interfaces;

namespace TransferService.Infrastructure.Messaging;

public class RabbitMqConnectionManager: IConnectionManager, IAsyncDisposable
{
    private readonly RabbitMqConnectionFactory _factory;
    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqConnectionManager(RabbitMqConnectionFactory factory)
    {
        _factory = factory;
    }
    
    async public Task<IChannel> GetChannelAsync()
    {
        if (_connection == null || !_connection.IsOpen)
        {
            if (_connection != null)
            {
                await _connection.DisposeAsync();
            }
   
            _connection = await _factory.CreateConnectionAsync();
        }

        if (_channel == null || !_channel.IsOpen)
        {
            if (_channel != null)
            {
                await _channel.DisposeAsync();
            }
            
            _channel = await _connection.CreateChannelAsync();
        }
        
        return _channel;
    }
    
    async public ValueTask DisposeAsync()
    {
        _connection?.Dispose();
        _channel?.Dispose();
    }
}