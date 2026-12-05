using Database.EfCore;
using Database.Entities;
using Microsoft.EntityFrameworkCore;
using User.Domain.Users;

namespace User.Infrastructure.Users;

public sealed class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<UserEntity?> GetByName(string name, CancellationToken cancellationToken) =>
        db.Users.SingleOrDefaultAsync(user => user.Name == name, cancellationToken);

    public async Task Add(UserEntity user, CancellationToken cancellationToken) =>
        await db.Users.AddAsync(user, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        db.SaveChangesAsync(cancellationToken);
}
