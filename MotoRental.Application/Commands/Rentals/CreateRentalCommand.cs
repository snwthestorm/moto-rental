using MediatR;
using MotoRental.Application.DTOs;

namespace MotoRental.Application.Commands.Rentals;

public record CreateRentalCommand(CreateRentalRequest Request) : IRequest<Unit>;