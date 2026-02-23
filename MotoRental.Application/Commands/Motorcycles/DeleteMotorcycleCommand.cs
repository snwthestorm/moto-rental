using MediatR;

namespace MotoRental.Application.Commands.Motorcycles;

public record DeleteMotorcycleCommand(string Id) : IRequest<Unit>;