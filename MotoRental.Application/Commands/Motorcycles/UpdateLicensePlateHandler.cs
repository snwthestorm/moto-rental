using MediatR;
using Microsoft.Extensions.Logging;
using MotoRental.Application.DTOs;
using MotoRental.Domain.Exceptions;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Application.Commands.Motorcycles;

public class UpdateLicensePlateHandler(IUnitOfWork unitOfWork, ILogger<UpdateLicensePlateHandler> logger)
    : IRequestHandler<UpdateLicensePlateCommand, MessageResponse>
{
    public async Task<MessageResponse> Handle(UpdateLicensePlateCommand command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating license plate for motorcycle {MotorcycleId}", command.Id);

        var motorcycle = await unitOfWork.Motorcycles.GetByIdAsync(command.Id, cancellationToken);
        if (motorcycle is null)
        {
            logger.LogWarning("Motorcycle {MotorcycleId} not found for plate update", command.Id);
            throw new NotFoundException("Dados inválidos");
        }

        var plateExists =
            await unitOfWork.Motorcycles.ExistsByLicensePlateAsync(command.Request.LicensePlate, cancellationToken);
        if (plateExists)
        {
            logger.LogWarning("Duplicate license plate attempted: {Plate}", command.Request.LicensePlate);
            throw new DuplicateException("Dados inválidos");
        }

        motorcycle.UpdateLicensePlate(command.Request.LicensePlate);
        
        await unitOfWork.Motorcycles.UpdateAsync(motorcycle, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("License plate updated to {Plate} for motorcycle {MotorcycleId}",
            command.Request.LicensePlate, command.Id);
        return new MessageResponse { Message = "Placa modificada com sucesso" };
    }
}