using FluentValidation;
using MotoRental.Application.Commands.Motorcycles;

namespace MotoRental.Application.Validators;

public class CreateMotorcycleValidator : AbstractValidator<CreateMotorcycleCommand>
{
    public CreateMotorcycleValidator()
    {
        RuleFor(x => x.Request.Identifier)
            .NotEmpty().WithMessage("O identificador da motocicleta é obrigatório.");

        RuleFor(x => x.Request.Year)
            .GreaterThan(0).WithMessage("O ano da motocicleta deve ser maior que zero.");

        RuleFor(x => x.Request.Model)
            .NotEmpty().WithMessage("O modelo da motocicleta é obrigatório.");

        RuleFor(x => x.Request.LicensePlate)
            .NotEmpty().WithMessage("A placa da motocicleta é obrigatória.");
    }
}