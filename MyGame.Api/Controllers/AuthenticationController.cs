using Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MyGame.Security.Contracts.Commands;
using MyGame.Security.Contracts.Configuration;
using MyGame.Security.Contracts.Models;

namespace MyGame.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthenticationController(IMediator mediator, IOptions<SecurityOptions> securityOptions) : ApiControllerBase(mediator)
{
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult> Login([FromBody] LoginCommand loginCommand, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(loginCommand, cancellationToken);
        if (!result.IsSuccessful) return BadRequest();
        
        SetAuthCookie(result.Token);
        return Ok();

    }

    [HttpPost("register")]
    public async Task<ActionResult> RegisterUser([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        if (!result.IsSuccessful) return BadRequest();
        
        SetAuthCookie(result.Token);
        return NoContent();
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(AuthCookie.Name, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        });
        return NoContent();
    }
    
    private void SetAuthCookie(string token)
    {
        Response.Cookies.Append(AuthCookie.Name, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            MaxAge = TimeSpan.FromMinutes(securityOptions.Value.JwtExpiry)
        });
    }
}