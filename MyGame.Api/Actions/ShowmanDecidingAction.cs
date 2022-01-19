using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public class ShowmanDecidingAction : IGameAction
    {
        public bool CanBePerformed(GameSession session)
        {
            return session.CurrentQuestion != null &&
                session.UserMakingABet == null &&
                session.UserAnsweringQuestion != null &&
                !session.ShowmanDeciding;
        }

        public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
        {
            session.ShowmanDeciding = true;
            session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.ShowmanDeciding,
                state.Timer
            });
        }
    }
}
