using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;

namespace MyGame.Sessions.Actions;

internal class StartCheckingFinaleAnswersLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session is { IsFinalRound: true, AnsweringFinalRound: true };
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        return mediator.Send(new StartCheckingFinaleAnswersCommand(session.Id), cancellationToken);
    }
}
