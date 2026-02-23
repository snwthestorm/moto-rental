using FluentValidation;
using MotoRental.Application.Commands.DeliveryDrivers;

namespace MotoRental.Application.Validators;

public class CreateDeliveryDriverValidator : AbstractValidator<CreateDeliveryDriverCommand>
{
    private static readonly string[] ValidCnhTypes = ["A", "B", "A+B", "AB"];

    public CreateDeliveryDriverValidator()
    {
        RuleFor(x => x.Request.Identifier)
            .NotEmpty().WithMessage("O identificador do entregador é obrigatório.");

        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("O nome do entregador é obrigatório.");

        RuleFor(x => x.Request.Cnpj)
            .NotEmpty().WithMessage("O CNPJ é obrigatório.")
            .Length(14).WithMessage("O CNPJ deve conter exatamente 14 dígitos numéricos.");

        RuleFor(x => x.Request.BirthDate)
            .LessThan(DateTime.UtcNow).WithMessage("A data de nascimento deve ser anterior à data atual.");

        RuleFor(x => x.Request.CnhNumber)
            .NotEmpty().WithMessage("O número da CNH é obrigatório.");

        RuleFor(x => x.Request.CnhType)
            .NotEmpty().WithMessage("O tipo da CNH é obrigatório.")
            .Must(type => ValidCnhTypes.Contains(type?.ToUpperInvariant())).WithMessage("O tipo da CNH deve ser um dos seguintes: A, B, A+B ou AB.");
    }
}