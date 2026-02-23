using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Events;
using MotoRental.Domain.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace MotoRental.Infrastructure.Messaging;

public class MotorcycleRegisteredConsumer(
    IServiceProvider serviceProvider,
    IConfiguration configuration,
    ILogger<MotorcycleRegisteredConsumer> logger) : BackgroundService, IAsyncDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private IChannel? _channel;
    private IConnection? _connection;

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null) await _channel.CloseAsync();
        if (_connection is not null) await _connection.CloseAsync();
        base.Dispose();
        GC.SuppressFinalize(this);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("MotorcycleRegisteredConsumer starting...");

        try
        {
            var factory = new ConnectionFactory
            {
                HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
                Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
                UserName = configuration["RabbitMQ:UserName"] ?? "guest",
                Password = configuration["RabbitMQ:Password"] ?? "guest"
            };

            _connection = await factory.CreateConnectionAsync(stoppingToken);
            _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

            const string queueName = "motorcycle-registered";
            await _channel.QueueDeclareAsync(queueName, true, false, false, cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += async (_, ea) =>
            {
                try
                {
                    var json = Encoding.UTF8.GetString(ea.Body.Span);

                    logger.LogInformation("Received motorcycle registered event: {Message}", json);

                    var motorcycleEvent = JsonSerializer.Deserialize<MotorcycleRegisteredEvent>(json, JsonOptions);

                    if (motorcycleEvent is not null && motorcycleEvent.Year == 2024)
                    {
                        logger.LogInformation(
                            "Motorcycle year is 2024! Storing notification for motorcycle {MotorcycleId}",
                            motorcycleEvent.MotorcycleId);

                        using var scope = serviceProvider.CreateScope();
                        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                        var notification = new Motorcycle2024Notification(
                            motorcycleEvent.MotorcycleId,
                            motorcycleEvent.Year,
                            motorcycleEvent.Model,
                            motorcycleEvent.LicensePlate
                        );

                        await unitOfWork.Motorcycle2024Notifications.AddAsync(notification, stoppingToken);
                        await unitOfWork.SaveChangesAsync(stoppingToken);

                        logger.LogInformation("2024 motorcycle notification stored successfully for {MotorcycleId}",
                            motorcycleEvent.MotorcycleId);
                    }

                    await _channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error processing motorcycle registered event");
                    await _channel.BasicNackAsync(ea.DeliveryTag, false, true, stoppingToken);
                }
            };

            await _channel.BasicConsumeAsync(queueName, false, consumer, stoppingToken);
            logger.LogInformation("MotorcycleRegisteredConsumer started and listening on queue: {QueueName}",
                queueName);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to start MotorcycleRegisteredConsumer. Consumer will not be active");
        }
    }
}