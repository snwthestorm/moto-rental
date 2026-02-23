using MediatR;
using Microsoft.Extensions.Logging;
using MotoRental.Application.DTOs;
using MotoRental.Application.Rentals;
using MotoRental.Domain.Exceptions;
using MotoRental.Domain.Interfaces;
using MotoRental.Domain.Rentals;

namespace MotoRental.Application.Commands.Rentals;

public class ReturnMotorcycleHandler(
    IUnitOfWork unitOfWork,
    RentalPricingService pricingService,
    ILogger<ReturnMotorcycleHandler> logger)
    : IRequestHandler<ReturnMotorcycleCommand, MessageResponse>
{
    public async Task<MessageResponse> Handle(ReturnMotorcycleCommand command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Processing motorcycle return for rental {RentalId}", command.Id);

        var rental = await unitOfWork.Rentals.GetByIdAsync(command.Id, cancellationToken);
        if (rental is null)
        {
            logger.LogWarning("Rental {RentalId} not found", command.Id);
            throw new NotFoundException("Dados inválidos");
        }

        var plan = RentalPlans.Get(rental.Plan);
        var totalCost =
            RentalPricingService.Calculate(plan, rental.StartDate, rental.ExpectedEndDate, command.Request.ReturnDate);

        rental.SetReturnDate(command.Request.ReturnDate);

        await unitOfWork.Rentals.UpdateAsync(rental, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Rental {RentalId} return processed. Total cost: {TotalCost}", command.Id, totalCost);
        return new MessageResponse { Message = "Data de devolução informada com sucesso" };
    }
}