using Microsoft.Extensions.Options;

using BuildingBlocks.Application.Auth;
using Database.Entities;
using User.Application.Auth;
using User.Domain.RefreshTokens;

namespace User.UnitTests;

public sealed class RefreshTokenIssuerTests
{
    private readonly Mock<IRefreshTokenRepository> _refreshTokens = new();
    private readonly Mock<IRefreshTokenFactory> _refreshTokenFactory = new();

    [Fact]
    public async Task IssueAsync_ValidUser_PersistsHashAndReturnsRawToken()
    {
        // Arrange
        var user = new UserEntity { Id = 1, Name = "anna" };
        RefreshTokenEntity? stored = null;
        _refreshTokenFactory
            .Setup(factory => factory.Create())
            .Returns("refresh-1");
        _refreshTokenFactory
            .Setup(factory => factory.Hash("refresh-1"))
            .Returns("hash:refresh-1");
        _refreshTokens
            .Setup(repository => repository.Add(It.IsAny<RefreshTokenEntity>(), CancellationToken.None))
            .Callback<RefreshTokenEntity, CancellationToken>((token, _) => stored = token)
            .Returns(Task.CompletedTask);
        _refreshTokens
            .Setup(repository => repository.SaveChangesAsync(CancellationToken.None))
            .Returns(Task.CompletedTask);
        var issuer = CreateIssuer();

        // Act
        var raw = await issuer.IssueAsync(user, CancellationToken.None);

        // Assert
        Assert.Equal("refresh-1", raw);
        Assert.NotNull(stored);
        Assert.Equal(user.Id, stored.UserId);
        Assert.Equal("hash:refresh-1", stored.TokenHash);
        Assert.Null(stored.RevokedAt);
        Assert.Equal(DateTimeKind.Utc, stored.CreatedAt.Kind);
        Assert.InRange(stored.CreatedAt, DateTime.UtcNow.AddSeconds(-5), DateTime.UtcNow.AddSeconds(1));
        Assert.Equal(stored.CreatedAt.AddDays(7), stored.ExpiresAt);
        _refreshTokens.Verify(repository => repository.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    private RefreshTokenIssuer CreateIssuer() =>
        new(
            _refreshTokens.Object,
            _refreshTokenFactory.Object,
            Options.Create(new JwtOptions { RefreshLifetime = TimeSpan.FromDays(7) }));
}
