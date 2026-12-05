using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BuildingBlocks.Application.Auth;
using User.Application.Auth;
using User.Domain.RefreshTokens;
using User.Domain.Users;
using User.Infrastructure.Auth;
using User.Infrastructure.RefreshTokens;
using User.Infrastructure.Users;

namespace User.Infrastructure;

public static class UserInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddUserInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
        services.AddSingleton<IJwtTokenFactory, JwtTokenFactory>();
        services.AddSingleton<IRefreshTokenFactory, RefreshTokenFactory>();
        services.AddScoped<IRefreshTokenIssuer, RefreshTokenIssuer>();
        return services;
    }
}
