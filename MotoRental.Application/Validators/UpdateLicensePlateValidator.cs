using FluentValidation;
using MotoRental.Application.Commands.Motorcycles;

namespace MotoRental.Application.Validators;

public class UpdateLicensePlateValidator : AbstractValidator<UpdateLicensePlateCommand>
{
    public UpdateLicensePlateValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("O identificador da motocicleta é obrigatório.");

        RuleFor(x => x.Request.LicensePlate)
            .NotEmpty().WithMessage("A nova placa da motocicleta é obrigatória.")
            .Matches("^[A-Z]{3}[0-9][A-Z][0-9]{2}$").WithMessage("A placa deve estar no formato válido do padrão Mercosul (ex: ABC1D23).");
    }
}