using System.Security.Cryptography;
using System.Text;
using User.Application.Auth;

namespace User.Infrastructure.Auth;

public sealed class RefreshTokenFactory : IRefreshTokenFactory
{
    public string Create() => Base64UrlEncode(RandomNumberGenerator.GetBytes(32));

    public string Hash(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
