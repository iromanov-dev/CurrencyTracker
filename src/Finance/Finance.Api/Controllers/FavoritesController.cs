using System.Security.Claims;
using BuildingBlocks.Application.Auth;
using Finance.Application.Cqrs.AddFavorite;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers;

[ApiController]
[Route("api/favorites")]
public sealed class FavoritesController(IMediator mediator) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Add(AddFavoriteInfo info, CancellationToken cancellationToken)
    {
        var userIdValue = HttpContext.User.FindFirstValue(AuthClaims.UserId);
        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        await mediator.Send(new AddFavoriteCommand(userId, info), cancellationToken);
        return NoContent();
    }
}
