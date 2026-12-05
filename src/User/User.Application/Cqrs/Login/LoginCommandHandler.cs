using FluentValidation;
using MediatR;
using BuildingBlocks.Application;
using BuildingBlocks.Application.Cqrs;
using User.Application.Auth;
using User.Domain.Users;

namespace User.Application.Cqrs.Login;

public sealed class LoginCommandHandler(
    IUserRepository usersRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenFactory jwtTokenFactory,
    IRefreshTokenIssuer refreshTokenIssuer,
    IValidator<LoginInfo> validator)
    : BaseCommandHandler<LoginInfo>(validator), IRequestHandler<LoginCommand, AuthView>
{
    public async Task<AuthView> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        await ValidateAsync(request.Info, cancellationToken);

        var user = await usersRepository.GetByName(request.Info.Name, cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Info.Password, user.Password))
        {
            throw new AppValidationException("Неверное имя или пароль");
        }

        var refreshToken = await refreshTokenIssuer.IssueAsync(user, cancellationToken);
        var token = jwtTokenFactory.Create(user);
        return new AuthView(token, refreshToken);
    }
}
