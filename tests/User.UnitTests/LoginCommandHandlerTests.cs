using BuildingBlocks.Application;
using Database.Entities;
using User.Application.Auth;
using User.Application.Cqrs.Login;
using User.Domain.Users;

namespace User.UnitTests;

public sealed class LoginCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtTokenFactory> _jwtTokenFactory = new();
    private readonly Mock<IRefreshTokenIssuer> _refreshTokenIssuer = new();

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsAccessAndRefreshTokens()
    {
        // Arrange
        var user = new UserEntity { Id = 1, Name = "anna", Password = "hash:secret1" };
        _users
            .Setup(repository => repository.GetByName(user.Name, CancellationToken.None))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(hasher => hasher.Verify("secret1", user.Password))
            .Returns(true);
        _jwtTokenFactory
            .Setup(factory => factory.Create(user))
            .Returns("1:anna");
        _refreshTokenIssuer
            .Setup(issuer => issuer.IssueAsync(user, CancellationToken.None))
            .ReturnsAsync("refresh-1");
        var handler = CreateHandler();

        // Act
        var result = await handler.Handle(new LoginCommand(new LoginInfo("anna", "secret1")), CancellationToken.None);

        // Assert
        Assert.Equal(new AuthView("1:anna", "refresh-1"), result);
        _refreshTokenIssuer.Verify(issuer => issuer.IssueAsync(user, CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownUser_ThrowsAndDoesNotIssueToken()
    {
        // Arrange
        _users
            .Setup(repository => repository.GetByName("anna", CancellationToken.None))
            .ReturnsAsync((UserEntity?)null);
        var handler = CreateHandler();

        // Act
        var act = () => handler.Handle(new LoginCommand(new LoginInfo("anna", "secret1")), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Equal("Неверное имя или пароль", exception.Message);
        _passwordHasher.Verify(
            hasher => hasher.Verify(It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
        _refreshTokenIssuer.Verify(
            issuer => issuer.IssueAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WrongPassword_ThrowsAndDoesNotIssueToken()
    {
        // Arrange
        var user = new UserEntity { Id = 1, Name = "anna", Password = "hash:secret1" };
        _users
            .Setup(repository => repository.GetByName(user.Name, CancellationToken.None))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(hasher => hasher.Verify("other", user.Password))
            .Returns(false);
        var handler = CreateHandler();

        // Act
        var act = () => handler.Handle(new LoginCommand(new LoginInfo("anna", "other")), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Equal("Неверное имя или пароль", exception.Message);
        _refreshTokenIssuer.Verify(
            issuer => issuer.IssueAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private LoginCommandHandler CreateHandler() =>
        new(
            _users.Object,
            _passwordHasher.Object,
            _jwtTokenFactory.Object,
            _refreshTokenIssuer.Object,
            new LoginInfoValidator());
}
