using MyGame.Api.Models;
using MyGame.Api.Operations;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public class SelectNextQuestionAction : IGameAction
    {
        private static readonly Random _random = new Random();

        public bool CanBePerformed(GameSession session)
        {
            return session.UserSelectingQuestion != null &&
                !session.DisplayingCorrectAnswer;
        }

        public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
        {
            var questions = session.Rounds[session.CurrentRound - 1].Themes.SelectMany(x => x.Questions).Where(x => !x.IsComplete).ToList();
            var question = questions[_random.Next(questions.Count)];
            await coordinator.ExecuteOperationAsync(session.Id, new SelectQuestionOperation(session.UserSelectingQuestion.Value, question.Id));
        }
    }
}
