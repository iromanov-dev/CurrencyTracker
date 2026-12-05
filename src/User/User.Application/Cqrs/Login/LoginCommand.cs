using MediatR;
using User.Application.Auth;

namespace User.Application.Cqrs.Login;

public sealed record LoginCommand(LoginInfo Info) : IRequest<AuthView>;
