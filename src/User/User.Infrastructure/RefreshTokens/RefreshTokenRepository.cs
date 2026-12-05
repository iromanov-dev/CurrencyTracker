using Database.EfCore;
using Database.Entities;
using Microsoft.EntityFrameworkCore;
using User.Domain.RefreshTokens;

namespace User.Infrastructure.RefreshTokens;

public sealed class RefreshTokenRepository(AppDbContext db) : IRefreshTokenRepository
{
    public async Task Add(RefreshTokenEntity token, CancellationToken cancellationToken) =>
        await db.RefreshTokens.AddAsync(token, cancellationToken);

    public Task<RefreshTokenEntity?> GetByHash(string tokenHash, CancellationToken cancellationToken) =>
        db.RefreshTokens
            .Include(token => token.User)
            .SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        db.SaveChangesAsync(cancellationToken);
}
