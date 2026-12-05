using Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database.EfCore.Configurations;

internal sealed class CurrencyConfiguration : IEntityTypeConfiguration<CurrencyEntity>
{
    public void Configure(EntityTypeBuilder<CurrencyEntity> builder)
    {
        builder.ToTable("currency");

        builder.HasKey(currency => currency.Id);

        builder.Property(currency => currency.Id)
            .HasColumnName("id");

        builder.Property(currency => currency.Name)
            .HasColumnName("name")
            .HasMaxLength(16)
            .IsRequired();

        builder.HasIndex(currency => currency.Name)
            .IsUnique();

        builder.Property(currency => currency.Rate)
            .HasColumnName("rate")
            .HasPrecision(18, 6);
    }
}
