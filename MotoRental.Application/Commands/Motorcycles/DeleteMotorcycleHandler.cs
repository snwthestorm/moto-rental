using MediatR;
using Microsoft.Extensions.Logging;
using MotoRental.Domain.Exceptions;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Application.Commands.Motorcycles;

public class DeleteMotorcycleHandler(IUnitOfWork unitOfWork, ILogger<DeleteMotorcycleHandler> logger)
    : IRequestHandler<DeleteMotorcycleCommand, Unit>
{
    public async Task<Unit> Handle(DeleteMotorcycleCommand command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Attempting to delete motorcycle {MotorcycleId}", command.Id);

        var motorcycle = await unitOfWork.Motorcycles.GetByIdAsync(command.Id, cancellationToken);
        if (motorcycle is null)
        {
            logger.LogWarning("Motorcycle {MotorcycleId} not found for deletion", command.Id);
            throw new NotFoundException("Dados inválidos");
        }

        var hasRentals = await unitOfWork.Rentals.ExistsByMotorcycleIdAsync(command.Id, cancellationToken);
        if (hasRentals)
        {
            logger.LogWarning("Cannot delete motorcycle {MotorcycleId}: has active rentals", command.Id);
            throw new BusinessRuleException("Dados inválidos");
        }

        await unitOfWork.Motorcycles.DeleteAsync(motorcycle, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Motorcycle {MotorcycleId} deleted successfully", command.Id);
        return Unit.Value;
    }
}