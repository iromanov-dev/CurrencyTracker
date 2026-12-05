using Database.Entities;

namespace User.Application.Auth;

public interface IRefreshTokenIssuer
{
    Task<string> IssueAsync(UserEntity user, CancellationToken cancellationToken);
}
