using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace ProcessingService.Infrastructure.Messaging;

public class RabbitMqConnectionFactory
{
    private readonly ConnectionFactory _factory;

    public RabbitMqConnectionFactory(IOptions<RabbitMqSettings> options)
    {
        var settings = options.Value;

        _factory = new ConnectionFactory
        {
            HostName = settings.Host,
            Port = settings.Port,
            UserName = settings.Username,
            Password = settings.Password,
            AutomaticRecoveryEnabled = false
        };
    }

    public Task<IConnection> CreateConnectionAsync(CancellationToken ct)
    {
        return _factory.CreateConnectionAsync(ct);
    }
}
