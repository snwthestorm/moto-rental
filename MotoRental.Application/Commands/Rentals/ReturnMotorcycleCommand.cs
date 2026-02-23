using MediatR;
using MotoRental.Application.DTOs;

namespace MotoRental.Application.Commands.Rentals;

public record ReturnMotorcycleCommand(string Id, ReturnMotorcycleRequest Request) : IRequest<MessageResponse>;