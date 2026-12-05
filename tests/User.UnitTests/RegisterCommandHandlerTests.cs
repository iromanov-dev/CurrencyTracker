using AutoMapper;

using BuildingBlocks.Application;
using Database.Entities;
using User.Application.Auth;
using User.Application.Cqrs.Register;
using User.Domain.Users;

namespace User.UnitTests;

public sealed class RegisterCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtTokenFactory> _jwtTokenFactory = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IRefreshTokenIssuer> _refreshTokenIssuer = new();

    [Fact]
    public async Task Handle_NewUser_StoresHashedPasswordAndReturnsTokens()
    {
        // Arrange
        var info = new RegisterInfo("anna", "secret1");
        var user = new UserEntity { Name = info.Name };
        _users
            .Setup(repository => repository.GetByName(info.Name, CancellationToken.None))
            .ReturnsAsync((UserEntity?)null);
        _users
            .Setup(repository => repository.Add(user, CancellationToken.None))
            .Returns(Task.CompletedTask);
        _users
            .Setup(repository => repository.SaveChangesAsync(CancellationToken.None))
            .Returns(Task.CompletedTask);
        _mapper
            .Setup(map => map.Map<UserEntity>(info))
            .Returns(user);
        _passwordHasher
            .Setup(hasher => hasher.Hash(info.Password))
            .Returns("hash:secret1");
        _refreshTokenIssuer
            .Setup(issuer => issuer.IssueAsync(user, CancellationToken.None))
            .ReturnsAsync("refresh-1");
        _jwtTokenFactory
            .Setup(factory => factory.Create(user))
            .Returns("1:anna");
        var handler = CreateHandler();

        // Act
        var result = await handler.Handle(new RegisterCommand(info), CancellationToken.None);

        // Assert
        Assert.Equal("hash:secret1", user.Password);
        Assert.Equal(new AuthView("1:anna", "refresh-1"), result);
        _users.Verify(repository => repository.Add(user, CancellationToken.None), Times.Once);
        _users.Verify(repository => repository.SaveChangesAsync(CancellationToken.None), Times.Once);
        _refreshTokenIssuer.Verify(issuer => issuer.IssueAsync(user, CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_DuplicateName_ThrowsAndDoesNotCreateUser()
    {
        // Arrange
        var info = new RegisterInfo("anna", "secret1");
        _users
            .Setup(repository => repository.GetByName(info.Name, CancellationToken.None))
            .ReturnsAsync(new UserEntity { Id = 1, Name = info.Name, Password = "hash:secret1" });
        var handler = CreateHandler();

        // Act
        var act = () => handler.Handle(new RegisterCommand(info), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Equal("Пользователь уже существует", exception.Message);
        _users.Verify(
            repository => repository.Add(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _users.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _refreshTokenIssuer.Verify(
            issuer => issuer.IssueAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_PasswordShorterThanMinimum_ThrowsAndDoesNotLookUpUser()
    {
        // Arrange
        var handler = CreateHandler();

        // Act
        var act = () => handler.Handle(new RegisterCommand(new RegisterInfo("anna", "123")), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Contains("'Password'", exception.Message);
        _users.Verify(
            repository => repository.GetByName(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private RegisterCommandHandler CreateHandler() =>
        new(
            _users.Object,
            _passwordHasher.Object,
            _jwtTokenFactory.Object,
            _mapper.Object,
            _refreshTokenIssuer.Object,
            new RegisterInfoValidator());
}
