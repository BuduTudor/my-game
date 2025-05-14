using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;

namespace MyGame.Sessions.Actions;

internal class SessionFinishedLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session is { IsFinalRound: true, DisplayingCorrectAnswer: true };
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        return mediator.Send(new SendSessionFinishedCommand(session.Id), cancellationToken);
    }
}
