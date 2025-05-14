using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;

namespace MyGame.Sessions.Actions;

internal class DisplaySponsoredQuestionLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session.DisplayingSponsoredMessage;
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        return mediator.Send(new DisplaySponsoredQuestionCommand(session.Id), cancellationToken);
    }
}
