namespace User.Application.Auth;

public interface IRefreshTokenFactory
{
    string Create();

    string Hash(string token);
}
