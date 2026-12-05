using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BuildingBlocks.Application.Auth;
using User.Application.Auth;
using User.Application.Cqrs.Login;
using User.Application.Cqrs.Logout;
using User.Application.Cqrs.Refresh;
using User.Application.Cqrs.Register;

namespace User.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class UsersController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<AuthView> Register(RegisterInfo info, CancellationToken cancellationToken) =>
        await mediator.Send(new RegisterCommand(info), cancellationToken);

    [HttpPost("login")]
    public async Task<AuthView> Login(LoginInfo info, CancellationToken cancellationToken) =>
        await mediator.Send(new LoginCommand(info), cancellationToken);

    [HttpPost("refresh")]
    public async Task<AuthView> Refresh(RefreshInfo info, CancellationToken cancellationToken) =>
        await mediator.Send(new RefreshCommand(info), cancellationToken);

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutInfo info, CancellationToken cancellationToken)
    {
        var userIdValue = HttpContext.User.FindFirstValue(AuthClaims.UserId);
        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        await mediator.Send(new LogoutCommand(userId, info), cancellationToken);
        return NoContent();
    }
}
