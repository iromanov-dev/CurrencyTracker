using Database.Entities;
using Finance.Domain.Currencies;

namespace Finance.Domain.Favorites;

public interface IFavoriteRepository
{
    Task<IReadOnlyCollection<CurrencyRateDto>> GetByUser(int userId, CancellationToken cancellationToken);
    Task<bool> Exists(int userId, int currencyId, CancellationToken cancellationToken);
    Task Add(FavoriteEntity favorite, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
