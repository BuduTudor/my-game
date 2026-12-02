using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Security.Contracts.Extensions;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Hubs;

[Authorize]
public class SessionHub(
    IDbContextFactory<MyGameContext> contextFactory,
    IGameSessionStorage gameSessionStorage,
    IMediator mediator)
    : Hub
{
    public async Task JoinSession(Guid sessionId)
    {
        var id = Context.User?.GetId();
        if (id == null) return;

        await using var context = await contextFactory.CreateDbContextAsync();
        var session = await context.Sessions
            .Include(x => x.Players)
            .FirstOrDefaultAsync(x => x.Id == sessionId);

        if (session == null || (session.ShowmanId != id && session.Players.All(x => x.Id != id))) return;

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
