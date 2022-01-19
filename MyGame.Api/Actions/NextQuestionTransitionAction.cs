using MyGame.Api.Models;
using MyGame.Api.Operations;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public class NextQuestionTransitionAction : IGameAction
    {
        public bool CanBePerformed(GameSession session)
        {
            return session.UserSelectingQuestion != null &&
                session.DisplayingCorrectAnswer;
        }

        public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
        {
            var questions = session.Rounds[session.CurrentRound - 1].Themes.SelectMany(x => x.Questions).Where(x => !x.IsComplete).ToList();
            if (!questions.Any())
            {
                await coordinator.ExecuteOperationAsync(session.Id, new SelectNextRoundOperation(session.Showman.Id));
                return;
            }

            session.CurrentQuestion = null;
            session.DisplayingCorrectAnswer = false;
            session.Timer = new GameSessionTimer(session.Rules.TimeToChooseQuestionByPlayers);
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.CurrentQuestion,
                state.DisplayingCorrectAnswer,
                state.Timer
            });
        }
    }
}
