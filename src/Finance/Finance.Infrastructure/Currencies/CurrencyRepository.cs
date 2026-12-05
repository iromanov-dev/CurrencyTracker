using Database.EfCore;
using Database.Entities;
using Finance.Domain.Currencies;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Currencies;

public sealed class CurrencyRepository(AppDbContext db) : ICurrencyRepository
{
    public Task<CurrencyEntity?> GetCurrencyByName(string name, CancellationToken cancellationToken) =>
        db.Currencies
            .AsNoTracking()
            .SingleOrDefaultAsync(currency => currency.Name == name, cancellationToken);
}
