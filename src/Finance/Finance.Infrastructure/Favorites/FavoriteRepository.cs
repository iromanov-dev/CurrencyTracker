using AutoMapper;
using AutoMapper.QueryableExtensions;
using Database.EfCore;
using Database.Entities;
using Finance.Domain.Currencies;
using Finance.Domain.Favorites;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Favorites;

public sealed class FavoriteRepository(AppDbContext db, IConfigurationProvider mapper) : IFavoriteRepository
{
    public async Task<IReadOnlyCollection<CurrencyRateDto>> GetByUser(int userId, CancellationToken cancellationToken)
    {
        return await db.Favorites
            .AsNoTracking()
            .Where(favorite => favorite.UserId == userId)
            .Select(favorite => favorite.Currency)
            .OrderBy(currency => currency.Name)
            .ProjectTo<CurrencyRateDto>(mapper)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> Exists(int userId, int currencyId, CancellationToken cancellationToken) =>
        db.Favorites.AnyAsync(
            favorite => favorite.UserId == userId && favorite.CurrencyId == currencyId,
            cancellationToken);

    public async Task Add(FavoriteEntity favorite, CancellationToken cancellationToken) =>
        await db.Favorites.AddAsync(favorite, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        db.SaveChangesAsync(cancellationToken);
}
