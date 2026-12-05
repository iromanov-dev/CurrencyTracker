using Finance.Domain.Currencies;
using Finance.Domain.Favorites;
using Finance.Infrastructure.Currencies;
using Finance.Infrastructure.Favorites;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure;

public static class FinanceInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddFinanceInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ICurrencyRepository, CurrencyRepository>();
        services.AddScoped<IFavoriteRepository, FavoriteRepository>();
        return services;
    }
}
