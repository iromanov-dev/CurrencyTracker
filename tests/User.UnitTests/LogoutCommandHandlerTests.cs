using BuildingBlocks.Application;
using Database.Entities;
using User.Application.Auth;
using User.Application.Cqrs.Logout;
using User.Domain.RefreshTokens;

namespace User.UnitTests;

public sealed class LogoutCommandHandlerTests
{
    private readonly Mock<IRefreshTokenRepository> _refreshTokens = new();
    private readonly Mock<IRefreshTokenFactory> _refreshTokenFactory = new();

    [Fact]
    public async Task Handle_ActiveToken_SetsRevokedAtAndSaves()
    {
        // Arrange
        var stored = Stored("hash:refresh-1", userId: 1);
        var before = DateTime.UtcNow;
        _refreshTokenFactory
            .Setup(factory => factory.Hash("refresh-1"))
            .Returns("hash:refresh-1");
        _refreshTokens
            .Setup(repository => repository.GetByHash("hash:refresh-1", CancellationToken.None))
            .ReturnsAsync(stored);
        _refreshTokens
            .Setup(repository => repository.SaveChangesAsync(CancellationToken.None))
            .Returns(Task.CompletedTask);
        var handler = CreateHandler();

        // Act
        await handler.Handle(new LogoutCommand(1, new LogoutInfo("refresh-1")), CancellationToken.None);

        // Assert
        Assert.NotNull(stored.RevokedAt);
        Assert.InRange(stored.RevokedAt.Value, before, DateTime.UtcNow.AddSeconds(1));
        _refreshTokens.Verify(repository => repository.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownToken_ThrowsAndDoesNotSave()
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
        var act = () => handler.Handle(new LogoutCommand(1, new LogoutInfo("missing")), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Equal("Недействительный refresh token", exception.Message);
        _refreshTokens.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_TokenOwnedByAnotherUser_ThrowsAndDoesNotRevoke()
    {
        // Arrange
        var stored = Stored("hash:refresh-1", userId: 2);
        _refreshTokenFactory
            .Setup(factory => factory.Hash("refresh-1"))
            .Returns("hash:refresh-1");
        _refreshTokens
            .Setup(repository => repository.GetByHash("hash:refresh-1", CancellationToken.None))
            .ReturnsAsync(stored);
        var handler = CreateHandler();

        // Act
        var act = () => handler.Handle(new LogoutCommand(1, new LogoutInfo("refresh-1")), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Equal("Недействительный refresh token", exception.Message);
        Assert.Null(stored.RevokedAt);
        _refreshTokens.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AlreadyRevokedToken_LeavesRevokedAtUnchanged()
    {
        // Arrange
        var revokedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var stored = Stored("hash:refresh-1", userId: 1, revokedAt);
        _refreshTokenFactory
            .Setup(factory => factory.Hash("refresh-1"))
            .Returns("hash:refresh-1");
        _refreshTokens
            .Setup(repository => repository.GetByHash("hash:refresh-1", CancellationToken.None))
            .ReturnsAsync(stored);
        var handler = CreateHandler();

        // Act
        await handler.Handle(new LogoutCommand(1, new LogoutInfo("refresh-1")), CancellationToken.None);

        // Assert
        Assert.Equal(revokedAt, stored.RevokedAt);
        _refreshTokens.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private LogoutCommandHandler CreateHandler() =>
        new(_refreshTokens.Object, _refreshTokenFactory.Object, new LogoutInfoValidator());

    private static RefreshTokenEntity Stored(string hash, int userId, DateTime? revokedAt = null) =>
        new()
        {
            UserId = userId,
            TokenHash = hash,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            ExpiresAt = DateTime.UtcNow.AddDays(6),
            RevokedAt = revokedAt
        };
}
