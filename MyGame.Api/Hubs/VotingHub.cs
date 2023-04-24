using Microsoft.AspNetCore.SignalR;
using MyGame.Api.Extensions;
using MyGame.Api.Services;

namespace MyGame.Api.Hubs;

public class VotingHub : Hub
{
    private readonly IVotingCoordinator _votingCoordinator;

    public VotingHub(IVotingCoordinator votingCoordinator)
    {
        _votingCoordinator = votingCoordinator;
    }

    public async Task JoinSession()
    {
        var userId = Context.User?.GetId();
        if (userId == null) return;

        await _votingCoordinator.JoinAsync(userId.Value);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var id = Context.User?.GetId();
        if (id == null)
        {
            await base.OnDisconnectedAsync(exception).ConfigureAwait(false);
            return;
        }

        await _votingCoordinator.DisconnectUserAsync(id.Value).ConfigureAwait(false);

        await base.OnDisconnectedAsync(exception).ConfigureAwait(false);
    }
}
