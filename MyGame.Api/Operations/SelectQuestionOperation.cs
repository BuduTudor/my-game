using MyGame.Api.DataAccess;
using MyGame.Api.Extensions;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class SelectQuestionOperation : IGameSessionOperation
    {
        public SelectQuestionOperation(Guid userId, Guid questionId)
        {
            UserId = userId;
            QuestionId = questionId;
        }

        public Guid UserId { get; }
        public Guid QuestionId { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (!session.IsStarted || session.PausedAt != null || session.CurrentQuestion != null) return;

            if (session.UserSelectingQuestion != UserId) return;

            var (theme, question) = session.FindQuestion(QuestionId);
            if (question == null || theme == null || question.IsComplete) return;

            session.CurrentQuestion = question.ToCurrentQuestion(theme, UserId);
            session.UserSelectingQuestion = null;
            session.LastQuestionSelectedBy = UserId;
            session.WrongAnswers.Clear();
            session.Timer = new GameSessionTimer(2);
            session.DisplayingSelectedQuestion = true;

            await coordinator.SendMessageToSession(session.Id, "QuestionSelected", QuestionId);
        }
    }
}
