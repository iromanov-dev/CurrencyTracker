using MediatR;

namespace Finance.Application.Cqrs.AddFavorite;

public sealed record AddFavoriteCommand(int UserId, AddFavoriteInfo Info) : IRequest;
