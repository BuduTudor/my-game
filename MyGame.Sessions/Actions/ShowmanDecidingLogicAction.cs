using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;

namespace MyGame.Sessions.Actions;

internal class ShowmanDecidingLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session is { CurrentQuestion: not null, UserMakingABet: null, UserAnsweringQuestion: not null, ShowmanDeciding: false };
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        return mediator.Send(new SetShowmanDecidingStateCommand(session.Id), cancellationToken);
    }
}
