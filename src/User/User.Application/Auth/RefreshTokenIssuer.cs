using Database.Entities;
using Microsoft.Extensions.Options;
using BuildingBlocks.Application.Auth;
using User.Domain.RefreshTokens;

namespace User.Application.Auth;

public sealed class RefreshTokenIssuer(
    IRefreshTokenRepository refreshTokens,
    IRefreshTokenFactory refreshTokenFactory,
    IOptions<JwtOptions> jwtOptions) : IRefreshTokenIssuer
{
    public async Task<string> IssueAsync(UserEntity user, CancellationToken cancellationToken)
    {
        var raw = refreshTokenFactory.Create();
        var now = DateTime.UtcNow;
        var tokenHash = refreshTokenFactory.Hash(raw);
        var expiresAt = now.Add(jwtOptions.Value.RefreshLifetime);
        var refreshToken = new RefreshTokenEntity
        {
            UserId = user.Id,
            TokenHash = tokenHash,
            CreatedAt = now,
            ExpiresAt = expiresAt
        };
        await refreshTokens.Add(refreshToken, cancellationToken);
        await refreshTokens.SaveChangesAsync(cancellationToken);
        return raw;
    }
}
