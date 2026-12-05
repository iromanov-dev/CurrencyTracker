using FluentValidation;

namespace Finance.Application.Cqrs.AddFavorite;

public sealed class AddFavoriteInfoValidator : AbstractValidator<AddFavoriteInfo>
{
    public AddFavoriteInfoValidator()
    {
        RuleFor(info => info.Name)
            .NotEmpty()
            .MaximumLength(16);
    }
}
