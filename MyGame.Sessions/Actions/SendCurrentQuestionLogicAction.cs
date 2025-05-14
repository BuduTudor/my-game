using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;

namespace MyGame.Sessions.Actions;

internal class SendCurrentQuestionLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session.DisplayingSelectedQuestion;
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        return mediator.Send(new SendCurrentQuestionCommand(session.Id), cancellationToken);
    }
}
