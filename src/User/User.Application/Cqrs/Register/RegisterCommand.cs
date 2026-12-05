using MediatR;
using User.Application.Auth;

namespace User.Application.Cqrs.Register;

public sealed record RegisterCommand(RegisterInfo Info) : IRequest<AuthView>;
