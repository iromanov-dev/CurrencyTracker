using FluentValidation;

namespace User.Application.Cqrs.Logout;

public sealed class LogoutInfoValidator : AbstractValidator<LogoutInfo>
{
    public LogoutInfoValidator()
    {
        RuleFor(info => info.RefreshToken)
            .NotEmpty();
    }
}
