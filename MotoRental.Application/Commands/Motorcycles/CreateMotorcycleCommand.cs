using MediatR;
using MotoRental.Application.DTOs;

namespace MotoRental.Application.Commands.Motorcycles;

public record CreateMotorcycleCommand(CreateMotorcycleRequest Request) : IRequest<Unit>;