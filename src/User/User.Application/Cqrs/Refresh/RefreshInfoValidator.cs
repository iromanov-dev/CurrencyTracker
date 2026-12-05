using FluentValidation;

namespace User.Application.Cqrs.Refresh;

public sealed class RefreshInfoValidator : AbstractValidator<RefreshInfo>
{
    public RefreshInfoValidator()
    {
        RuleFor(info => info.RefreshToken)
            .NotEmpty();
    }
}
