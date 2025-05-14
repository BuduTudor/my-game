using Mediator;
using MyGame.Security.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Actions;

internal class SubmitAnswerCorrectnessLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session is { CurrentQuestion: not null, UserMakingABet: null };
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        using (new UserImpersonator(session.GetImpersonatedUser(session.Showman.Id)))
        {
            return mediator.Send(new SubmitAnswerCorrectnessCommand(session.Id, false), cancellationToken);
        }
    }
}
