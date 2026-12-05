using MediatR;

namespace Finance.Application.Cqrs.GetRates;

public sealed record GetRatesQuery(int UserId) : IRequest<IReadOnlyCollection<CurrencyRateView>>;
