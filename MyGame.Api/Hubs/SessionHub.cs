using Microsoft.AspNetCore.SignalR;
using MyGame.Api.Extensions;
using MyGame.Api.Operations;
using MyGame.Api.Services;

namespace MyGame.Api.Hubs;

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

        if (!await _gameCoordinator.CanJoinAsync(sessionId, id.Value).ConfigureAwait(false))
        {
            _logger.LogWarning("{UserId} cannot join {SessionId}", id.Value, sessionId);
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, sessionId.ToString()).ConfigureAwait(false);

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new JoinSessionOperation(id.Value)).ConfigureAwait(false);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var id = Context.User?.GetId();
        if (id == null)
        {
            await base.OnDisconnectedAsync(exception).ConfigureAwait(false);
            return;
        }

        await _gameCoordinator.DisconnectUserAsync(id.Value).ConfigureAwait(false);

        await base.OnDisconnectedAsync(exception).ConfigureAwait(false);
    }
}
