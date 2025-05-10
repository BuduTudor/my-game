using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using MyGame.Security.Contracts.Extensions;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Hubs;

[Authorize]
public class SessionHub : Hub
{
    private readonly IGameCoordinator _gameCoordinator;
    private readonly ILogger<IGameCoordinator> _logger;
    private readonly IGameSessionStorage _gameSessionStorage;

    public SessionHub(IGameCoordinator gameCoordinator, ILogger<IGameCoordinator> logger, IGameSessionStorage gameSessionStorage)
    {
        _gameCoordinator = gameCoordinator;
        _logger = logger;
        _gameSessionStorage = gameSessionStorage;
    }

    public async Task JoinSession(Guid sessionId)
    {
        var id = Context.User?.GetId();
        if (id == null) return;

        var session = _gameSessionStorage.Get(sessionId);
        if (session == null) return;

        if (session.Showman.Id != id && !session.Players.Any(x => x.Id == id)) return;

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

        await _gameCoordinator.DisconnectUserAsync(id.Value);

        await base.OnDisconnectedAsync(exception);
    }
}
