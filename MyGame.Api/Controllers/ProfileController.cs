using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyGame.Api.DataAccess;
using MyGame.Api.Extensions;
using MyGame.Api.Models;

namespace MyGame.Api.Controllers;

[Route("api/profile")]
[ApiController]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly MyGameContext _myGameContext;

    public ProfileController(MyGameContext myGameContext)
    {
        _myGameContext = myGameContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var id = User.GetId();
        if (id == null) return Unauthorized();

        var user = await _myGameContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false);
        if (user == null) return Unauthorized();

        return Ok(user.ToProfileInfo());
    }
    
    [HttpPost]
    public async Task<IActionResult> UpdateProfile([FromBody] ProfileInfo profileInfo, CancellationToken cancellationToken)
    {
        var id = User.GetId();
        if (id == null) return Unauthorized();

        var user = await _myGameContext.Users.FirstOrDefaultAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false);
        if (user == null) return Unauthorized();

        user.Apply(profileInfo);
        await _myGameContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Ok();
    }
}
