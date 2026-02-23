using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MotoRental.Domain.Interfaces;
using RabbitMQ.Client;

namespace MotoRental.Infrastructure.Messaging;

public class RabbitMqPublisher : IMessagePublisher, IAsyncDisposable
{
    private readonly IChannel? _channel;
    private readonly IConnection? _connection;
    private readonly ILogger<RabbitMqPublisher> _logger;

    private RabbitMqPublisher(IConnection? connection, IChannel? channel, ILogger<RabbitMqPublisher> logger)
    {
        _connection = connection;
        _channel = channel;
        _logger = logger;
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null) await _channel.CloseAsync();
        if (_connection is not null) await _connection.CloseAsync();
        GC.SuppressFinalize(this);
    }

    public async Task PublishAsync<T>(T message, string queueName, CancellationToken cancellationToken = default)
        where T : class
    {
        var json = JsonSerializer.Serialize(message);

        _logger.LogInformation("Publishing message to queue {QueueName}: {Message}", queueName, json);

        if (_channel is null)
        {
            _logger.LogWarning("RabbitMQ channel not available. Message logged but not published: {Message}", json);
            return;
        }

        await _channel.QueueDeclareAsync(queueName, true, false, false, null, cancellationToken: cancellationToken);

        var properties = new BasicProperties { Persistent = true };
        await _channel.BasicPublishAsync("", queueName, false, properties, Encoding.UTF8.GetBytes(json),
            cancellationToken);

        _logger.LogInformation("Message published to queue {QueueName} successfully", queueName);
    }

    public static async Task<RabbitMqPublisher> CreateAsync(IConfiguration configuration,
        ILogger<RabbitMqPublisher> logger)
    {
        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = configuration["RabbitMQ:UserName"] ?? "guest",
            Password = configuration["RabbitMQ:Password"] ?? "guest"
        };

        try
        {
            var connection = await factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();
            logger.LogInformation("RabbitMQ connection established successfully");
            return new RabbitMqPublisher(connection, channel, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to connect to RabbitMQ. Messages will be logged but not published");
            return new RabbitMqPublisher(null, null, logger);
        }
    }
}