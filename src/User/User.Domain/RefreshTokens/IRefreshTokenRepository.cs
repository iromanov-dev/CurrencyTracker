using Database.Entities;

namespace User.Domain.RefreshTokens;

public interface IRefreshTokenRepository
{
    Task Add(RefreshTokenEntity token, CancellationToken cancellationToken);
    Task<RefreshTokenEntity?> GetByHash(string tokenHash, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
