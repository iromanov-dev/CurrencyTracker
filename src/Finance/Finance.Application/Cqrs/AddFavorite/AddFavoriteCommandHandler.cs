using BuildingBlocks.Application;
using BuildingBlocks.Application.Cqrs;
using Database.Entities;
using Finance.Domain.Currencies;
using Finance.Domain.Favorites;
using FluentValidation;
using MediatR;

namespace Finance.Application.Cqrs.AddFavorite;

public sealed class AddFavoriteCommandHandler(
    ICurrencyRepository currenciesRepository,
    IFavoriteRepository favoritesRepository,
    IValidator<AddFavoriteInfo> validator)
    : BaseCommandHandler<AddFavoriteInfo>(validator), IRequestHandler<AddFavoriteCommand>
{
    public async Task Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        await ValidateAsync(request.Info, cancellationToken);

        var currency = await currenciesRepository.GetCurrencyByName(request.Info.Name, cancellationToken);
        if (currency is null)
        {
            throw new AppValidationException("Валюта не найдена");
        }

        if (await favoritesRepository.Exists(request.UserId, currency.Id, cancellationToken))
        {
            throw new AppValidationException("Валюта уже в избранном");
        }

        var favorite = new FavoriteEntity
        {
            UserId = request.UserId,
            CurrencyId = currency.Id
        };
        await favoritesRepository.Add(favorite, cancellationToken);
        await favoritesRepository.SaveChangesAsync(cancellationToken);
    }
}
