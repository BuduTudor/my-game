using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;

namespace MyGame.Sessions.Actions;

internal class NextQuestionTransitionLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session is { UserSelectingQuestion: not null, DisplayingCorrectAnswer: true };
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        return mediator.Send(new TransitionToNextQuestionCommand(session.Id), cancellationToken);
    }
}
