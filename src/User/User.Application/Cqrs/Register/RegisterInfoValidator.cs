using FluentValidation;

namespace User.Application.Cqrs.Register;

public sealed class RegisterInfoValidator : AbstractValidator<RegisterInfo>
{
    public RegisterInfoValidator()
    {
        RuleFor(info => info.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(info => info.Password)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(128);
    }
}
