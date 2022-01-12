using Microsoft.AspNetCore.SignalR;
using MyGame.Api.Extensions;
using MyGame.Api.Services;

namespace MyGame.Api.Hubs
{
    public class SessionHub : Hub
    {
        private readonly IGameCoordinator _gameCoordinator;

        public SessionHub(IGameCoordinator gameCoordinator)
        {
            _gameCoordinator = gameCoordinator;
        }

        public async Task JoinSession(Guid sessionId)
        {
            var id = Context.User?.GetId();
            if (id == null) return;

            await Groups.AddToGroupAsync(Context.ConnectionId, sessionId.ToString());

            await _gameCoordinator.JoinSessionAsync(sessionId, id.Value);
            await _gameCoordinator.SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.Players,
                state.Showman,
            });
            await _gameCoordinator.SendPlayerAvatarsAsync(sessionId);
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
}
