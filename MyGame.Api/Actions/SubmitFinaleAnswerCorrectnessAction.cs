using MyGame.Api.Models;
using MyGame.Api.Operations;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public class SubmitFinaleAnswerCorrectnessAction : IGameAction
    {
        public bool CanBePerformed(GameSession session)
        {
            return session.IsFinalRound &&
                session.UserAwaitingFinaleDecision != null;
        }

        public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
        {
            await coordinator.ExecuteOperationAsync(session.Id, new SubmitAnswerCorrectnessOperation(session.Showman.Id, false));
        }
    }
}
