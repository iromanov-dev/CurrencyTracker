namespace Database.Entities;

public class FavoriteEntity
{
    public int UserId { get; set; }

    public int CurrencyId { get; set; }

    public UserEntity User { get; set; } = null!;

    public CurrencyEntity Currency { get; set; } = null!;
}
