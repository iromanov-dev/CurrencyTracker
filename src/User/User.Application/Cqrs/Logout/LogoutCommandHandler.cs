using FluentValidation;
using MediatR;
using BuildingBlocks.Application;
using BuildingBlocks.Application.Cqrs;
using User.Application.Auth;
using User.Domain.RefreshTokens;

namespace User.Application.Cqrs.Logout;

public sealed class LogoutCommandHandler(
    IRefreshTokenRepository refreshTokens,
    IRefreshTokenFactory refreshTokenFactory,
    IValidator<LogoutInfo> validator)
    : BaseCommandHandler<LogoutInfo>(validator), IRequestHandler<LogoutCommand>
{
    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        await ValidateAsync(request.Info, cancellationToken);

        var tokenHash = refreshTokenFactory.Hash(request.Info.RefreshToken);
        var stored = await refreshTokens.GetByHash(tokenHash, cancellationToken);

        if (stored is null || stored.UserId != request.UserId)
        {
            throw new AppValidationException("Недействительный refresh token");
        }

        if (stored.RevokedAt is not null)
        {
            return;
        }

        stored.RevokedAt = DateTime.UtcNow;
        await refreshTokens.SaveChangesAsync(cancellationToken);
    }
}
