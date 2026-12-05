using AutoMapper;
using FluentValidation;
using MediatR;
using BuildingBlocks.Application;
using BuildingBlocks.Application.Cqrs;
using Database.Entities;
using User.Application.Auth;
using User.Domain.Users;

namespace User.Application.Cqrs.Register;

public sealed class RegisterCommandHandler(
    IUserRepository usersRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenFactory jwtTokenFactory,
    IMapper mapper,
    IRefreshTokenIssuer refreshTokenIssuer,
    IValidator<RegisterInfo> validator)
    : BaseCommandHandler<RegisterInfo>(validator), IRequestHandler<RegisterCommand, AuthView>
{
    public async Task<AuthView> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        await ValidateAsync(request.Info, cancellationToken);

        var existing = await usersRepository.GetByName(request.Info.Name, cancellationToken);
        if (existing is not null)
        {
            throw new AppValidationException("Пользователь уже существует");
        }

        var user = mapper.Map<UserEntity>(request.Info);
        user.Password = passwordHasher.Hash(request.Info.Password);
        await usersRepository.Add(user, cancellationToken);
        await usersRepository.SaveChangesAsync(cancellationToken);

        var refreshToken = await refreshTokenIssuer.IssueAsync(user, cancellationToken);
        var token = jwtTokenFactory.Create(user);
        return new AuthView(token, refreshToken);
    }
}
