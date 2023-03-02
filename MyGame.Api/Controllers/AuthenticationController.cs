using Microsoft.AspNetCore.Mvc;
using MyGame.Api.Commands;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthenticationController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult<AuthenticationResult>> Login([FromBody] UserCredentials userCredentials, CancellationToken cancellationToken)
    {
        if (userCredentials == null)
        {
            return BadRequest();
        }

        return await _authenticationService.AuthenticateAsync(userCredentials, cancellationToken).ConfigureAwait(false);
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthenticationResult>> RegisterUser([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
    {
        if (command == null)
        {
            return BadRequest();
        }
        return await _authenticationService.RegisterAsync(command, cancellationToken).ConfigureAwait(false);
    }
}