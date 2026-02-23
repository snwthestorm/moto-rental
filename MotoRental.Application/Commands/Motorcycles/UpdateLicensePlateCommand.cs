using MediatR;
using MotoRental.Application.DTOs;

namespace MotoRental.Application.Commands.Motorcycles;

public record UpdateLicensePlateCommand(string Id, UpdateLicensePlateRequest Request) : IRequest<MessageResponse>;