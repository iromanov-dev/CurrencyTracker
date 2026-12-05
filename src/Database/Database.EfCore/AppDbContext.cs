using Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace Database.EfCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<CurrencyEntity> Currencies => Set<CurrencyEntity>();

    public DbSet<UserEntity> Users => Set<UserEntity>();

    public DbSet<FavoriteEntity> Favorites => Set<FavoriteEntity>();

    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
