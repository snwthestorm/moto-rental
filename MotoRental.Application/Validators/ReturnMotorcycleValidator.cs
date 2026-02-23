using FluentValidation;
using MotoRental.Application.Commands.Rentals;

namespace MotoRental.Application.Validators;

public class ReturnMotorcycleValidator : AbstractValidator<ReturnMotorcycleCommand>
{
    public ReturnMotorcycleValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("O identificador do aluguel é obrigatório para registrar a devolução.");

        RuleFor(x => x.Request.ReturnDate)
            .NotEmpty().WithMessage("A data de devolução é obrigatória.")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("A data de devolução não pode ser futura.");
    }
}