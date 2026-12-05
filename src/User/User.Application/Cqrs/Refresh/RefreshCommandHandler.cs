using FluentValidation;
using MediatR;
using BuildingBlocks.Application;
using BuildingBlocks.Application.Cqrs;
using User.Application.Auth;
using User.Domain.RefreshTokens;

namespace User.Application.Cqrs.Refresh;

public sealed class RefreshCommandHandler(
    IRefreshTokenRepository refreshTokens,
    IRefreshTokenFactory refreshTokenFactory,
    IJwtTokenFactory jwtTokenFactory,
    IRefreshTokenIssuer refreshTokenIssuer,
    IValidator<RefreshInfo> validator)
    : BaseCommandHandler<RefreshInfo>(validator), IRequestHandler<RefreshCommand, AuthView>
{
    public async Task<AuthView> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        await ValidateAsync(request.Info, cancellationToken);

        var tokenHash = refreshTokenFactory.Hash(request.Info.RefreshToken);
        var stored = await refreshTokens.GetByHash(tokenHash, cancellationToken);

        if (stored?.User is null || stored.RevokedAt is not null || stored.ExpiresAt <= DateTime.UtcNow)
        {
            throw new AppValidationException("Недействительный refresh token");
        }

        stored.RevokedAt = DateTime.UtcNow;
        var refreshToken = await refreshTokenIssuer.IssueAsync(stored.User, cancellationToken);
        var token = jwtTokenFactory.Create(stored.User);
        return new AuthView(token, refreshToken);
    }
}
