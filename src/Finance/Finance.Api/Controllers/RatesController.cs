using System.Security.Claims;
using BuildingBlocks.Application.Auth;
using Finance.Application.Cqrs.GetRates;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers;

[ApiController]
[Route("api/rates")]
public sealed class RatesController(IMediator mediator) : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var userIdValue = HttpContext.User.FindFirstValue(AuthClaims.UserId);
        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var rates = await mediator.Send(new GetRatesQuery(userId), cancellationToken);
        return Ok(rates);
    }
}
