using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;

namespace MyGame.Sessions.Actions;

internal class PresentingRoundLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session.PresentingRound;
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        return mediator.Send(new StartPresentingRoundCommand(session.Id), cancellationToken);
    }
}
