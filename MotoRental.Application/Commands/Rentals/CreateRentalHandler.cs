using MediatR;
using Microsoft.Extensions.Logging;
using MotoRental.Application.Rentals;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Exceptions;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Application.Commands.Rentals;

public class CreateRentalHandler(IUnitOfWork unitOfWork, ILogger<CreateRentalHandler> logger)
    : IRequestHandler<CreateRentalCommand, Unit>
{
    public async Task<Unit> Handle(CreateRentalCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        logger.LogInformation("Creating rental for driver {DriverId}, motorcycle {MotoId}, plan {Plan} days",
            request.DeliveryDriverId, request.MotorcycleId, request.Plan);

        if (!RentalPlans.Exists(request.Plan))
            throw new BusinessRuleException("Dados inválidos");

        var plan = RentalPlans.Get(request.Plan);

        var driver = await unitOfWork.DeliveryDrivers.GetByIdAsync(request.DeliveryDriverId, cancellationToken);
        if (driver is null)
        {
            logger.LogWarning("Delivery driver {DriverId} not found", request.DeliveryDriverId);
            throw new NotFoundException("Dados inválidos");
        }

        if (!driver.CanRent())
        {
            logger.LogWarning("Driver {DriverId} does not have CNH category A", request.DeliveryDriverId);
            throw new BusinessRuleException("Dados inválidos");
        }

        var motorcycle = await unitOfWork.Motorcycles.GetByIdAsync(request.MotorcycleId, cancellationToken);
        if (motorcycle is null)
        {
            logger.LogWarning("Motorcycle {MotoId} not found", request.MotorcycleId);
            throw new NotFoundException("Dados inválidos");
        }

        var rental = new Rental(
            request.DeliveryDriverId,
            request.MotorcycleId,
            request.StartDate,
            request.EndDate,
            request.ExpectedEndDate,
            request.Plan,
            plan.DailyRate);

        await unitOfWork.Rentals.AddAsync(rental, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Rental {RentalId} created successfully with daily rate {DailyRate}", rental.Id,
            plan.DailyRate);
        return Unit.Value;
    }
}