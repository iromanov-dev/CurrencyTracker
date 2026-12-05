using Database.Entities;

namespace Finance.Domain.Currencies;

public interface ICurrencyRepository
{
    Task<CurrencyEntity?> GetCurrencyByName(string name, CancellationToken cancellationToken);
}
