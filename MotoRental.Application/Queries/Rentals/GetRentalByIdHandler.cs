using MediatR;
using Microsoft.Extensions.Logging;
using MotoRental.Application.DTOs;
using MotoRental.Domain.Exceptions;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Application.Queries.Rentals;

public class GetRentalByIdHandler(IUnitOfWork unitOfWork, ILogger<GetRentalByIdHandler> logger)
    : IRequestHandler<GetRentalByIdQuery, RentalResponse>
{
    public async Task<RentalResponse> Handle(GetRentalByIdQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Querying rental by id: {RentalId}", request.Id);

        var rental = await unitOfWork.Rentals.GetByIdAsync(request.Id, cancellationToken);

        if (rental is not null)
            return new RentalResponse
            {
                Identifier = rental.Id,
                DailyRate = rental.DailyRate,
                DeliveryDriverId = rental.DeliveryDriverId,
                MotorcycleId = rental.MotorcycleId,
                StartDate = rental.StartDate,
                EndDate = rental.EndDate,
                ExpectedEndDate = rental.ExpectedEndDate,
                ReturnDate = rental.ReturnDate
            };
        
        logger.LogWarning("Rental {RentalId} not found", request.Id);
        
        throw new NotFoundException("Locação não encontrada");
    }
}

public record GetRentalByIdQuery(string Id) : IRequest<RentalResponse>;