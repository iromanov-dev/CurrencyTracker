using FluentValidation;

namespace BuildingBlocks.Application.Cqrs;

public abstract class BaseCommandHandler<TInfo>(IValidator<TInfo> validator)
{
    protected async Task ValidateAsync(TInfo info, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(info, cancellationToken);
        if (!result.IsValid)
        {
            var message = string.Join(Environment.NewLine, result.Errors.Select(error => error.ErrorMessage));
            throw new AppValidationException(message);
        }
    }
}
