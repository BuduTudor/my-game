using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using MyGame.Security.Contracts;
using MyGame.Sessions.Operations;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Hubs;

public class SessionHub : Hub
{
    private readonly IGameCoordinator _gameCoordinator;
    private readonly ILogger<IGameCoordinator> _logger;

    public SessionHub(IGameCoordinator gameCoordinator, ILogger<IGameCoordinator> logger)
    {
        _gameCoordinator = gameCoordinator;
        _logger = logger;
    }

    public async Task JoinSession(Guid sessionId)
    {
        var id = Context.User?.GetId();
        if (id == null) return;

        if (!await _gameCoordinator.CanJoinAsync(sessionId, id.Value))
        {
            _logger.LogWarning("{UserId} cannot join {SessionId}", id.Value, sessionId);
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, sessionId.ToString());

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new JoinSessionOperation(id.Value));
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
