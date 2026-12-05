using Database.Entities;

namespace User.Application.Auth;

public interface IJwtTokenFactory
{
    string Create(UserEntity user);
}
