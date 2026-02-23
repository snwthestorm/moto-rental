using MediatR;
using Microsoft.Extensions.Logging;
using MotoRental.Domain.Exceptions;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Application.Commands.DeliveryDrivers;

public class UploadCnhImageHandler(
    IUnitOfWork unitOfWork,
    IFileStorageService fileStorage,
    ILogger<UploadCnhImageHandler> logger) : IRequestHandler<UploadCnhImageCommand, Unit>
{
    public async Task<Unit> Handle(UploadCnhImageCommand command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Uploading CNH image for driver {DriverId}", command.Id);

        var driver = await unitOfWork.DeliveryDrivers.GetByIdAsync(command.Id, cancellationToken);
        if (driver is null)
        {
            logger.LogWarning("Delivery driver {DriverId} not found for CNH upload", command.Id);
            throw new NotFoundException("Dados inválidos");
        }

        if (string.IsNullOrWhiteSpace(command.Request.CnhImage)) throw new BusinessRuleException("Dados inválidos");

        var imageBytes = Convert.FromBase64String(command.Request.CnhImage);
        var fileName = $"{command.Id}_cnh.png";
        var imagePath = await fileStorage.UploadAsync(imageBytes, fileName, "image/png", cancellationToken);

        driver.UpdateCnhImage(imagePath);

        await unitOfWork.DeliveryDrivers.UpdateAsync(driver, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("CNH image updated for driver {DriverId} at {Path}", command.Id, imagePath);

        return Unit.Value;
    }
}