using FluentValidation;
using MotoRental.Application.Commands.Rentals;
using MotoRental.Application.Rentals;

namespace MotoRental.Application.Validators;

public class CreateRentalValidator : AbstractValidator<CreateRentalCommand>
{
    public CreateRentalValidator()
    {
        RuleFor(x => x.Request.DeliveryDriverId)
            .NotEmpty().WithMessage("O identificador do entregador é obrigatório.");

        RuleFor(x => x.Request.MotorcycleId)
            .NotEmpty().WithMessage("O identificador da motocicleta é obrigatório.");

        RuleFor(x => x.Request.StartDate)
            .NotEmpty().WithMessage("A data de início do aluguel é obrigatória.");

        RuleFor(x => x.Request.EndDate)
            .NotEmpty().WithMessage("A data de término do aluguel é obrigatória.")
            .GreaterThan(x => x.Request.StartDate).WithMessage("A data de término deve ser posterior à data de início.");

        RuleFor(x => x.Request.ExpectedEndDate)
            .NotEmpty().WithMessage("A data prevista para término é obrigatória.");

        RuleFor(x => x.Request.Plan)
            .Must(RentalPlans.Exists).WithMessage("O plano selecionado é inválido. Os planos disponíveis são: 7, 15, 30, 45 ou 50 dias.");
    }
}