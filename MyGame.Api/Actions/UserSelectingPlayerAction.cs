using MyGame.Api.Models;
using MyGame.Api.Operations;
using MyGame.Api.Services;

namespace MyGame.Api.Actions;

public class UserSelectingPlayerAction : IGameAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session.UserSelectingPlayer != null;
    }

    public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
    {
        await coordinator
            .ExecuteOperationAsync(session.Id, new SelectRandomEligiblePlayerOperation(session.UserSelectingPlayer))
            .ConfigureAwait(false);
    }
}
