using MediatR;
using MotoRental.Application.DTOs;

namespace MotoRental.Application.Commands.DeliveryDrivers;

public record CreateDeliveryDriverCommand(CreateDeliveryDriverRequest Request) : IRequest<Unit>;