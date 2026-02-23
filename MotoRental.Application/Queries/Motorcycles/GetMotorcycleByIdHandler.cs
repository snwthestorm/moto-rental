using MediatR;
using Microsoft.Extensions.Logging;
using MotoRental.Application.DTOs;
using MotoRental.Domain.Exceptions;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Application.Queries.Motorcycles;

public class GetMotorcycleByIdHandler(IUnitOfWork unitOfWork, ILogger<GetMotorcycleByIdHandler> logger)
    : IRequestHandler<GetMotorcycleByIdQuery, MotorcycleResponse>
{
    public async Task<MotorcycleResponse> Handle(GetMotorcycleByIdQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Querying motorcycle by id: {MotorcycleId}", request.Id);

        var motorcycle = await unitOfWork.Motorcycles.GetByIdAsync(request.Id, cancellationToken);

        if (motorcycle is not null)
            return new MotorcycleResponse
            {
                Identifier = motorcycle.Id,
                Year = motorcycle.Year,
                Model = motorcycle.Model,
                LicensePlate = motorcycle.LicensePlate
            };

        logger.LogWarning("Motorcycle {MotorcycleId} not found", request.Id);

        throw new NotFoundException("Moto não encontrada");
    }
}

public record GetMotorcycleByIdQuery(string Id) : IRequest<MotorcycleResponse>;