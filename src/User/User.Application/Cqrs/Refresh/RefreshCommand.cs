using MediatR;
using User.Application.Auth;

namespace User.Application.Cqrs.Refresh;

public sealed record RefreshCommand(RefreshInfo Info) : IRequest<AuthView>;
