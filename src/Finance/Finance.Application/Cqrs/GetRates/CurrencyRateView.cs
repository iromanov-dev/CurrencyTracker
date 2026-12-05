namespace Finance.Application.Cqrs.GetRates;

public sealed record CurrencyRateView(string Name, decimal Rate);
