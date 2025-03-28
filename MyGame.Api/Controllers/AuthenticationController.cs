using Mediator;
using Microsoft.AspNetCore.Mvc;
using MyGame.Security.Contracts.Commands;
using MyGame.Security.Contracts.Responses;

namespace MyGame.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthenticationController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult<AuthenticationResult>> Login([FromBody] LoginCommand loginCommand, CancellationToken cancellationToken)
    {
        return await Mediator.Send(loginCommand, cancellationToken);
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthenticationResult>> RegisterUser([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
    {
        return await Mediator.Send(command, cancellationToken);
    }
}