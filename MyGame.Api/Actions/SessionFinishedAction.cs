using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public class SessionFinishedAction : IGameAction
    {
        public bool CanBePerformed(GameSession session)
        {
            return session.IsFinalRound &&
                session.DisplayingCorrectAnswer;
        }

        public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
        {
            session.DisplayingCorrectAnswer = false;
            session.FinishedOn = DateTime.UtcNow;
            session.Timer = null;
            session.RequiresSave = true;
            session.CurrentQuestion = null;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.DisplayingCorrectAnswer,
                state.Timer,
                state.IsFinished,
                state.CurrentQuestion
            });
        }
    }
}
