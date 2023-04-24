using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGame.Api.Extensions;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Controllers;

[Route("api/voting")]
[ApiController]
[Authorize]
public class VotingController : ControllerBase
{
    private readonly IVotingCoordinator _votingCoordinator;

    public VotingController(IVotingCoordinator votingCoordinator)
    {
        _votingCoordinator = votingCoordinator;
    }

    [HttpPut("vote")]
    public async Task<IActionResult> VoteAsync([FromBody] VotingSessionVote vote)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _votingCoordinator.VoteAsync(userId.Value, vote.VoteOption);

        return NoContent();
    }

    [HttpPut("autodecide")]
    public async Task<IActionResult> AutoDecideAsync()
    {
        await _votingCoordinator.AutoDecideAsync();

        return NoContent();
    }

    [HttpPut("reset")]
    public async Task<IActionResult> ResetAsync()
    {
        await _votingCoordinator.ResetStateAsync();

        return NoContent();
    }
}
