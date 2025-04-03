using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Operations;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Actions;

internal class SubmitAnswerCorrectnessAction : IGameAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session.CurrentQuestion != null &&
            session.UserMakingABet == null;
    }

    public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
    {
        await coordinator
            .ExecuteOperationAsync(session.Id, new SubmitAnswerCorrectnessOperation(session.Showman.Id, false));
    }
}
