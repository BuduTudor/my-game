using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public class PresentingRoundAction : IGameAction
    {
        public bool CanBePerformed(GameSession session)
        {
            return session.PresentingRound;
        }

        public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
        {
            session.PresentingRound = false;
            if (session.IsFinalRound)
            {
                session.Timer = new GameSessionTimer(session.Rules.TimeToSelectFinalTheme);
            }
            else if (session.UserSelectingQuestion == null)
            {
                session.UserSelectingPlayer = session.Showman.Id;
                session.Timer = new GameSessionTimer(session.Rules.TimeToGiveSecretQuestionAway);
            }
            else
            {
                session.Timer = new GameSessionTimer(session.Rules.TimeToChooseQuestionByPlayers);
            }
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.PresentingRound,
                state.UserSelectingPlayer,
                state.UserSelectingQuestion,
                state.Timer
            });
        }
    }
}
