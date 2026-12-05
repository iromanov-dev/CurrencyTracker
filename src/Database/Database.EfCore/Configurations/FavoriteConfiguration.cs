using Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database.EfCore.Configurations;

internal sealed class FavoriteConfiguration : IEntityTypeConfiguration<FavoriteEntity>
{
    public void Configure(EntityTypeBuilder<FavoriteEntity> builder)
    {
        builder.ToTable("favorite");

        builder.HasKey(favorite => new { favorite.UserId, favorite.CurrencyId });

        builder.Property(favorite => favorite.UserId)
            .HasColumnName("user_id");

        builder.Property(favorite => favorite.CurrencyId)
            .HasColumnName("currency_id");

        builder.HasOne(favorite => favorite.User)
            .WithMany(user => user.Favorites)
            .HasForeignKey(favorite => favorite.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(favorite => favorite.Currency)
            .WithMany(currency => currency.Favorites)
            .HasForeignKey(favorite => favorite.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
