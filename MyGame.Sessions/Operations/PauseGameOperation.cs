using MyGame.Database;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Operations;

public class PauseGameOperation : IGameSessionOperation
{
    public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
    {
        if (session.PausedAt == null)
        {
            session.PausedAt = DateTime.UtcNow;
            session.Timer?.Pause();
        }
        else
        {
            session.PausedAt = null;
            session.Timer?.Unpause();
        }

        session.RequiresSave = true;

        await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.IsPaused,
            state.Timer
        });
    }
}
