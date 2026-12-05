using MediatR;

namespace User.Application.Cqrs.Logout;

public sealed record LogoutCommand(int UserId, LogoutInfo Info) : IRequest;
