using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using MotoRental.Domain.Exceptions;

namespace MotoRental.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators,
    ILogger<ValidationBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validatorList = validators as IValidator<TRequest>[] ?? validators.ToArray();

        if (validatorList.Length == 0) return await next(cancellationToken);

        var context = new ValidationContext<TRequest>(request);

        var validationResults =
            await Task.WhenAll(validatorList.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count > 0)
        {
            logger.LogWarning("Validation failed for {RequestType}: {Errors}", typeof(TRequest).Name, failures);
            throw new BusinessRuleException("Dados inválidos");
        }

        return await next(cancellationToken);
    }
}