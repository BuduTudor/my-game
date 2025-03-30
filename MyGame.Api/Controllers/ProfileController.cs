using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGame.Security.Contracts.Commands;
using MyGame.Security.Contracts.Queries;
using MyGame.Security.Contracts.Responses;

namespace MyGame.Api.Controllers;

[Route("api/profile")]
[ApiController]
[Authorize]
public class ProfileController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpGet]
    public async Task<ActionResult<ProfileInfo>> GetProfile(CancellationToken cancellationToken)
    {
        var user = await Mediator.Send(new GetProfileInfoQuery(), cancellationToken);
        if (user == null) return Unauthorized();

        return user;
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand command, CancellationToken cancellationToken)
    {
        await Mediator.Send(command, cancellationToken);

        return NoContent();
    }
}
