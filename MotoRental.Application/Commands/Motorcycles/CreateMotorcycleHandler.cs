using MediatR;
using Microsoft.Extensions.Logging;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Events;
using MotoRental.Domain.Exceptions;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Application.Commands.Motorcycles;

public class CreateMotorcycleHandler(
    IUnitOfWork unitOfWork,
    IMessagePublisher messagePublisher,
    ILogger<CreateMotorcycleHandler> logger)
    : IRequestHandler<CreateMotorcycleCommand, Unit>
{
    public async Task<Unit> Handle(CreateMotorcycleCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        logger.LogInformation("Creating motorcycle with id {MotorcycleId}, plate {Plate}", request.Identifier,
            request.LicensePlate);

        var plateExists =
            await unitOfWork.Motorcycles.ExistsByLicensePlateAsync(request.LicensePlate, cancellationToken);
        if (plateExists)
        {
            logger.LogWarning("Duplicate license plate attempted: {Plate}", request.LicensePlate);
            throw new DuplicateException("Dados inválidos");
        }

        var motorcycle = new Motorcycle(request.Identifier, request.Year, request.Model, request.LicensePlate);

        await unitOfWork.Motorcycles.AddAsync(motorcycle, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        foreach (var domainEvent in motorcycle.DomainEvents)
        {
            if (domainEvent is not MotorcycleRegisteredEvent registeredEvent) continue;

            logger.LogInformation("Publishing MotorcycleRegisteredEvent for motorcycle {MotorcycleId}, year {Year}",
                registeredEvent.MotorcycleId, registeredEvent.Year);
            await messagePublisher.PublishAsync(registeredEvent, "motorcycle-registered", cancellationToken);
        }

        motorcycle.ClearDomainEvents();

        logger.LogInformation("Motorcycle {MotorcycleId} created successfully", request.Identifier);
        return Unit.Value;
    }
}