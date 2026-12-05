using FluentValidation;

namespace User.Application.Cqrs.Login;

public sealed class LoginInfoValidator : AbstractValidator<LoginInfo>
{
    public LoginInfoValidator()
    {
        RuleFor(info => info.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(info => info.Password)
            .NotEmpty()
            .MaximumLength(128);
    }
}
