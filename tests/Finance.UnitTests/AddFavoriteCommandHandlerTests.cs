using BuildingBlocks.Application;
using Database.Entities;
using Finance.Application.Cqrs.AddFavorite;
using Finance.Domain.Currencies;
using Finance.Domain.Favorites;

namespace Finance.UnitTests;

public sealed class AddFavoriteCommandHandlerTests
{
    private readonly Mock<ICurrencyRepository> _currencies = new();
    private readonly Mock<IFavoriteRepository> _favorites = new();

    [Fact]
    public async Task Handle_KnownCurrency_StoresFavoriteForUser()
    {
        // Arrange
        var currency = new CurrencyEntity { Id = 3, Name = "USD" };
        _currencies
            .Setup(repository => repository.GetCurrencyByName("USD", CancellationToken.None))
            .ReturnsAsync(currency);
        _favorites
            .Setup(repository => repository.Exists(5, currency.Id, CancellationToken.None))
            .ReturnsAsync(false);
        _favorites
            .Setup(repository => repository.Add(It.IsAny<FavoriteEntity>(), CancellationToken.None))
            .Returns(Task.CompletedTask);
        _favorites
            .Setup(repository => repository.SaveChangesAsync(CancellationToken.None))
            .Returns(Task.CompletedTask);
        var handler = CreateHandler();

        // Act
        await handler.Handle(new AddFavoriteCommand(5, new AddFavoriteInfo("USD")), CancellationToken.None);

        // Assert
        _favorites.Verify(
            repository => repository.Add(
                It.Is<FavoriteEntity>(favorite => favorite.UserId == 5 && favorite.CurrencyId == currency.Id),
                CancellationToken.None),
            Times.Once);
        _favorites.Verify(repository => repository.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownCurrency_ThrowsAndDoesNotAdd()
    {
        // Arrange
        _currencies
            .Setup(repository => repository.GetCurrencyByName("USD", CancellationToken.None))
            .ReturnsAsync((CurrencyEntity?)null);
        var handler = CreateHandler();

        // Act
        var act = () => handler.Handle(new AddFavoriteCommand(5, new AddFavoriteInfo("USD")), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Equal("Валюта не найдена", exception.Message);
        _favorites.Verify(
            repository => repository.Add(It.IsAny<FavoriteEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _favorites.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DuplicateCurrency_ThrowsAndDoesNotAdd()
    {
        // Arrange
        var currency = new CurrencyEntity { Id = 3, Name = "USD" };
        _currencies
            .Setup(repository => repository.GetCurrencyByName("USD", CancellationToken.None))
            .ReturnsAsync(currency);
        _favorites
            .Setup(repository => repository.Exists(5, currency.Id, CancellationToken.None))
            .ReturnsAsync(true);
        var handler = CreateHandler();

        // Act
        var act = () => handler.Handle(new AddFavoriteCommand(5, new AddFavoriteInfo("USD")), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Equal("Валюта уже в избранном", exception.Message);
        _favorites.Verify(
            repository => repository.Add(It.IsAny<FavoriteEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _favorites.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_EmptyName_ThrowsAndDoesNotLookUpCurrency()
    {
        // Arrange
        var handler = CreateHandler();

        // Act
        var act = () => handler.Handle(new AddFavoriteCommand(5, new AddFavoriteInfo("")), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<AppValidationException>(act);
        Assert.Contains("'Name'", exception.Message);
        _currencies.Verify(
            repository => repository.GetCurrencyByName(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private AddFavoriteCommandHandler CreateHandler() =>
        new(_currencies.Object, _favorites.Object, new AddFavoriteInfoValidator());
}
