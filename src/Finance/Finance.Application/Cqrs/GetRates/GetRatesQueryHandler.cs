using AutoMapper;
using Finance.Domain.Favorites;
using MediatR;

namespace Finance.Application.Cqrs.GetRates;

public sealed class GetRatesQueryHandler(IFavoriteRepository favoritesRepository, IMapper mapper)
    : IRequestHandler<GetRatesQuery, IReadOnlyCollection<CurrencyRateView>>
{
    public async Task<IReadOnlyCollection<CurrencyRateView>> Handle(GetRatesQuery request, CancellationToken cancellationToken)
    {
        var rates = await favoritesRepository.GetByUser(request.UserId, cancellationToken);
        return mapper.Map<IReadOnlyCollection<CurrencyRateView>>(rates);
    }
}
