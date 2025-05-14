using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using MyGame.Security.Contracts.Extensions;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Hubs;

[Authorize]
public class SessionHub(
    IGameSessionStorage gameSessionStorage,
    IMediator mediator)
    : Hub
{

    public async Task JoinSession(Guid sessionId)
    {
        var id = Context.User?.GetId();
        if (id == null) return;

        var session = gameSessionStorage.Get(sessionId);
        if (session == null) return;

        if (session.Showman.Id != id && session.Players.All(x => x.Id != id)) return;

        await Groups.AddToGroupAsync(Context.ConnectionId, sessionId.ToString());
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var id = Context.User?.GetId();
        if (id == null)
        {
            await base.OnDisconnectedAsync(exception);
            return;
        }

        await mediator.Send(new DisconnectUserCommand(id.Value));

        await base.OnDisconnectedAsync(exception);
    }
}
