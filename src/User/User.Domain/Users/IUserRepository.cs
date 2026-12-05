using Database.Entities;

namespace User.Domain.Users;

public interface IUserRepository
{
    Task<UserEntity?> GetByName(string name, CancellationToken cancellationToken);
    Task Add(UserEntity user, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
