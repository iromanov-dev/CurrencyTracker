using AutoMapper;

using Finance.Application.Cqrs.GetRates;
using Finance.Domain.Currencies;
using Finance.Domain.Favorites;

namespace Finance.UnitTests;

public sealed class GetRatesQueryHandlerTests
{
    private readonly Mock<IFavoriteRepository> _favorites = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact]
    public async Task Handle_UserHasFavorites_ReturnsMappedRates()
    {
        // Arrange
        IReadOnlyCollection<CurrencyRateDto> rates =
        [
            new CurrencyRateDto("EUR", 100m),
            new CurrencyRateDto("USD", 90.5m)
        ];
        IReadOnlyCollection<CurrencyRateView> views =
        [
            new CurrencyRateView("EUR", 100m),
            new CurrencyRateView("USD", 90.5m)
        ];
        _favorites
            .Setup(repository => repository.GetByUser(5, CancellationToken.None))
            .ReturnsAsync(rates);
        _mapper
            .Setup(map => map.Map<IReadOnlyCollection<CurrencyRateView>>(rates))
            .Returns(views);
        var handler = CreateHandler();

        // Act
        var result = await handler.Handle(new GetRatesQuery(5), CancellationToken.None);

        // Assert
        Assert.Equal(views, result);
        _favorites.Verify(repository => repository.GetByUser(5, CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_NoFavorites_ReturnsEmptyCollection()
    {
        // Arrange
        IReadOnlyCollection<CurrencyRateDto> rates = [];
        IReadOnlyCollection<CurrencyRateView> views = [];
        _favorites
            .Setup(repository => repository.GetByUser(5, CancellationToken.None))
            .ReturnsAsync(rates);
        _mapper
            .Setup(map => map.Map<IReadOnlyCollection<CurrencyRateView>>(rates))
            .Returns(views);
        var handler = CreateHandler();

        // Act
        var result = await handler.Handle(new GetRatesQuery(5), CancellationToken.None);

        // Assert
        Assert.Empty(result);
        _favorites.Verify(repository => repository.GetByUser(5, CancellationToken.None), Times.Once);
    }

    private GetRatesQueryHandler CreateHandler() => new(_favorites.Object, _mapper.Object);
}
