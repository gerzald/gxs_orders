using System.Text;
using gxs_taskplatform.Api.Application.Tasks.Processing;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace gxs_taskplatform.Api.Messaging;

public sealed class RabbitMqTaskQueue : ITaskQueue, IAsyncDisposable
{
    private readonly RabbitMqOptions _options;
    private readonly SemaphoreSlim _connectionLock = new(1, 1);
    private readonly SemaphoreSlim _publishLock = new(1, 1);

    private IConnection? _connection;
    private IChannel? _publishChannel;
    private IChannel? _consumeChannel;

    public RabbitMqTaskQueue(IOptions<RabbitMqOptions> options)
    {
        _options = options.Value;
    }

    public async ValueTask EnqueueAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        byte[] body = Encoding.UTF8.GetBytes(idempotencyKey);
        BasicProperties properties = new() { Persistent = true };

        await _publishLock.WaitAsync(cancellationToken);
        try
        {
            IChannel channel = await GetPublishChannelAsync(cancellationToken);
            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: _options.QueueName,
                mandatory: false,
                basicProperties: properties,
                body: body,
                cancellationToken: cancellationToken);
        }
        finally
        {
            _publishLock.Release();
        }
    }

    public async Task ConsumeAsync(Func<string, Task> handler, CancellationToken cancellationToken)
    {
        IConnection connection = await GetConnectionAsync(cancellationToken);
        _consumeChannel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await DeclareQueueAsync(_consumeChannel, cancellationToken);
        await _consumeChannel.BasicQosAsync(0, 1, false, cancellationToken);

        AsyncEventingBasicConsumer consumer = new(_consumeChannel);
        consumer.ReceivedAsync += async (_, args) =>
        {
            string key = Encoding.UTF8.GetString(args.Body.Span);
            await handler(key);
            await _consumeChannel.BasicAckAsync(args.DeliveryTag, false);
        };

        await _consumeChannel.BasicConsumeAsync(_options.QueueName, false, consumer, cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_consumeChannel is not null)
            await _consumeChannel.DisposeAsync();

        if (_publishChannel is not null)
            await _publishChannel.DisposeAsync();

        if (_connection is not null)
            await _connection.DisposeAsync();

        _connectionLock.Dispose();
        _publishLock.Dispose();
    }

    private async Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken)
    {
        if (_connection is { IsOpen: true })
            return _connection;

        await _connectionLock.WaitAsync(cancellationToken);
        try
        {
            if (_connection is { IsOpen: true })
                return _connection;

            ConnectionFactory factory = new()
            {
                HostName = _options.HostName,
                Port = _options.Port,
                UserName = _options.UserName,
                Password = _options.Password,
                VirtualHost = _options.VirtualHost
            };

            _connection = await factory.CreateConnectionAsync(cancellationToken);
            return _connection;
        }
        finally
        {
            _connectionLock.Release();
        }
    }

    private async Task<IChannel> GetPublishChannelAsync(CancellationToken cancellationToken)
    {
        if (_publishChannel is { IsOpen: true })
            return _publishChannel;

        IConnection connection = await GetConnectionAsync(cancellationToken);

        CreateChannelOptions channelOptions = new(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true);

        _publishChannel = await connection.CreateChannelAsync(channelOptions, cancellationToken);
        await DeclareQueueAsync(_publishChannel, cancellationToken);
        return _publishChannel;
    }

    private Task DeclareQueueAsync(IChannel channel, CancellationToken cancellationToken)
    {
        return channel.QueueDeclareAsync(
            queue: _options.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);
    }
}
