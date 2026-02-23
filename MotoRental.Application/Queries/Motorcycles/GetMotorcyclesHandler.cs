using MediatR;
using Microsoft.Extensions.Logging;
using MotoRental.Application.DTOs;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Application.Queries.Motorcycles;

public class GetMotorcyclesHandler(IUnitOfWork unitOfWork, ILogger<GetMotorcyclesHandler> logger)
    : IRequestHandler<GetMotorcyclesQuery, IEnumerable<MotorcycleResponse>>
{
    public async Task<IEnumerable<MotorcycleResponse>> Handle(GetMotorcyclesQuery request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Querying motorcycles with plate filter: {Plate}", request.LicensePlate ?? "none");

        var motorcycles = await unitOfWork.Motorcycles.GetAllAsync(request.LicensePlate, cancellationToken);

        return motorcycles.Select(m => new MotorcycleResponse
        {
            Identifier = m.Id,
            Year = m.Year,
            Model = m.Model,
            LicensePlate = m.LicensePlate
        });
    }
}

public record GetMotorcyclesQuery(string? LicensePlate) : IRequest<IEnumerable<MotorcycleResponse>>;