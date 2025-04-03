using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Operations;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Actions;

public class UserSelectingPlayerAction : IGameAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session.UserSelectingPlayer != null;
    }

    public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
    {
        await coordinator
            .ExecuteOperationAsync(session.Id, new SelectRandomEligiblePlayerOperation(session.UserSelectingPlayer));
    }
}
