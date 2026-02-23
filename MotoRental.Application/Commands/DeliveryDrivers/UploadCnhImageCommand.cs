using MediatR;
using MotoRental.Application.DTOs;

namespace MotoRental.Application.Commands.DeliveryDrivers;

public record UploadCnhImageCommand(string Id, UpdateCnhImageRequest Request) : IRequest<Unit>;