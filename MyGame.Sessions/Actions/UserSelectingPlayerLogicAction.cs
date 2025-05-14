using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;

namespace MyGame.Sessions.Actions;

public class UserSelectingPlayerLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session.UserSelectingPlayer != null;
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        return mediator.Send(new SelectRandomEligiblePlayerCommand(session.Id, session.UserSelectingPlayer),
            cancellationToken);
    }
}
