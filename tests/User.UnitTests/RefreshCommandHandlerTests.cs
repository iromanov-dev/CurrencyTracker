using BuildingBlocks.Application;
using Database.Entities;
using User.Application.Auth;
using User.Application.Cqrs.Refresh;
using User.Domain.RefreshTokens;

namespace User.UnitTests;

public sealed class RefreshCommandHandlerTests
{
    private readonly Mock<IRefreshTokenRepository> _refreshTokens = new();
    private readonly Mock<IRefreshTokenFactory> _refreshTokenFactory = new();
    private readonly Mock<IJwtTokenFactory> _jwtTokenFactory = new();
    private readonly Mock<IRefreshTokenIssuer> _refreshTokenIssuer = new();

    [Fact]
    public async Task Handle_ActiveToken_RevokesItAndReturnsNewTokens()
    {
        // Arrange
        var user = new UserEntity { Id = 1, Name = "anna" };
        var stored = Stored("hash:current", user);
        var before = DateTime.UtcNow;
        _refreshTokenFactory
            .Setup(factory => factory.Hash("current"))
            .Returns("hash:current");
        _refreshTokens
            .Setup(repository => repository.GetByHash("hash:current", CancellationToken.None))
            .ReturnsAsync(stored);
        _refreshTokenIssuer
            .Setup(issuer => issuer.IssueAsync(user, CancellationToken.None))
            .ReturnsAsync("refresh-1");
        _jwtTokenFactory
            .Setup(factory => factory.Create(user))
            .Returns("1:anna");
        var handler = CreateHandler();

        // Act
        var result = await handler.Handle(new RefreshCommand(new RefreshInfo("current")), CancellationToken.None);

        // Assert
        Assert.Equal(new AuthView("1:anna", "refresh-1"), result);
        Assert.NotNull(stored.RevokedAt);
        Assert.InRange(stored.RevokedAt.Value, before, DateTime.UtcNow.AddSeconds(1));
        _refreshTokenIssuer.Verify(issuer => issuer.IssueAsync(user, CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownToken_ThrowsAndDoesNotIssueToken()
    {
        // Arrange
        _refreshTokenFactory
            .Setup(factory => factory.Hash("missing"))
            .Returns("hash:missing");
        _refreshTokens
            .Setup(repository => repository.GetByHash("hash:missing", CancellationToken.None))
            .ReturnsAsync((RefreshTokenEntity?)null);
        var handler = CreateHandler();

        // Act
        var act = () => handler.Handle(new RefreshCommand(new RefreshInfo("missing")), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Equal("Недействительный refresh token", exception.Message);
        _refreshTokenIssuer.Verify(
            issuer => issuer.IssueAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_RevokedToken_ThrowsAndDoesNotIssueToken()
    {
        // Arrange
        var user = new UserEntity { Id = 1, Name = "anna" };
        var revokedAt = DateTime.UtcNow;
        var stored = Stored("hash:current", user, revokedAt);
        _refreshTokenFactory
            .Setup(factory => factory.Hash("current"))
            .Returns("hash:current");
        _refreshTokens
            .Setup(repository => repository.GetByHash("hash:current", CancellationToken.None))
            .ReturnsAsync(stored);
        var handler = CreateHandler();

        // Act
        var act = () => handler.Handle(new RefreshCommand(new RefreshInfo("current")), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Equal("Недействительный refresh token", exception.Message);
        Assert.Equal(revokedAt, stored.RevokedAt);
        _refreshTokenIssuer.Verify(
            issuer => issuer.IssueAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ExpiredToken_ThrowsAndDoesNotRevoke()
    {
        // Arrange
        var user = new UserEntity { Id = 1, Name = "anna" };
        var stored = Stored("hash:current", user);
        stored.ExpiresAt = DateTime.UtcNow.AddMinutes(-1);
        _refreshTokenFactory
            .Setup(factory => factory.Hash("current"))
            .Returns("hash:current");
        _refreshTokens
            .Setup(repository => repository.GetByHash("hash:current", CancellationToken.None))
            .ReturnsAsync(stored);
        var handler = CreateHandler();

        // Act
        var act = () => handler.Handle(new RefreshCommand(new RefreshInfo("current")), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Equal("Недействительный refresh token", exception.Message);
        Assert.Null(stored.RevokedAt);
        _refreshTokenIssuer.Verify(
            issuer => issuer.IssueAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private RefreshCommandHandler CreateHandler() =>
        new(
            _refreshTokens.Object,
            _refreshTokenFactory.Object,
            _jwtTokenFactory.Object,
            _refreshTokenIssuer.Object,
            new RefreshInfoValidator());

    private static RefreshTokenEntity Stored(string hash, UserEntity user, DateTime? revokedAt = null) =>
        new()
        {
            UserId = user.Id,
            User = user,
            TokenHash = hash,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            ExpiresAt = DateTime.UtcNow.AddDays(6),
            RevokedAt = revokedAt
        };
}
