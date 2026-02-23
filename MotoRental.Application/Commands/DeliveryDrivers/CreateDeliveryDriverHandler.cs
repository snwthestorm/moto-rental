using MediatR;
using Microsoft.Extensions.Logging;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Enums;
using MotoRental.Domain.Exceptions;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Application.Commands.DeliveryDrivers;

public class CreateDeliveryDriverHandler(
    IUnitOfWork unitOfWork,
    IFileStorageService fileStorage,
    ILogger<CreateDeliveryDriverHandler> logger)
    : IRequestHandler<CreateDeliveryDriverCommand, Unit>
{
    public async Task<Unit> Handle(CreateDeliveryDriverCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        logger.LogInformation("Creating delivery driver with id {DriverId}", request.Identifier);

        var cnpjExists = await unitOfWork.DeliveryDrivers.ExistsByCnpjAsync(request.Cnpj, cancellationToken);

        if (cnpjExists)
        {
            logger.LogWarning("Duplicate CNPJ attempted: {Cnpj}", request.Cnpj);
            throw new DuplicateException("Dados inválidos");
        }

        var cnhExists = await unitOfWork.DeliveryDrivers.ExistsByCnhNumberAsync(request.CnhNumber, cancellationToken);
        if (cnhExists)
        {
            logger.LogWarning("Duplicate CNH number attempted: {CnhNumber}", request.CnhNumber);
            throw new DuplicateException("Dados inválidos");
        }

        if (!Enum.TryParse<CnhType>(request.CnhType.Replace("+", ""), true, out var cnhType))
        {
            logger.LogWarning("Invalid CNH type: {CnhType}", request.CnhType);
            throw new BusinessRuleException("Dados inválidos");
        }

        string? imagePath = null;
        if (!string.IsNullOrWhiteSpace(request.CnhImage))
        {
            var imageBytes = Convert.FromBase64String(request.CnhImage);
            imagePath = await fileStorage.UploadAsync(imageBytes, $"{request.Identifier}_cnh.png", "image/png",
                cancellationToken);
            logger.LogInformation("CNH image stored for driver {DriverId} at {Path}", request.Identifier, imagePath);
        }

        var driver = new DeliveryDriver(
            request.Identifier,
            request.Name,
            request.Cnpj,
            request.BirthDate,
            request.CnhNumber,
            cnhType,
            imagePath
        );

        await unitOfWork.DeliveryDrivers.AddAsync(driver, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Delivery driver {DriverId} created successfully", request.Identifier);

        return Unit.Value;
    }
}