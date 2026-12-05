using Database.Entities;
using Microsoft.AspNetCore.Identity;
using User.Application.Auth;

namespace User.Infrastructure.Auth;

public sealed class IdentityPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<UserEntity> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(default!, password);

    public bool Verify(string password, string passwordHash) =>
        _hasher.VerifyHashedPassword(default!, passwordHash, password) is not PasswordVerificationResult.Failed;
}
