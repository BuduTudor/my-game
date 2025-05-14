using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;

namespace MyGame.Sessions.Actions;

internal class StartCollectingFinaleAnswersLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session is { IsFinalRound: true, BettingOnFinalRound: true };
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        return mediator.Send(new StartCollectingFinaleAnswersCommand(session.Id), cancellationToken);
    }
}
