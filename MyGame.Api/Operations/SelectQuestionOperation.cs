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

            var extraTime = session.CurrentQuestion.QuestionParts.Select(x => x.Length ?? 0).Sum();

            if (question.IsSecretQuestion && session.Players.Where(x => x.Id != UserId && !x.IsDisconnected).Count() >= 1)
            {
                session.Timer = new GameSessionTimer(session.Rules.TimeToGiveSecretQuestionAway);
                session.UserSelectingPlayer = UserId;
            }
            else if (question.IsAuction)
            {
                session.Timer = new GameSessionTimer(session.Rules.TimeToMakeABet);
                session.UserMakingABet = UserId;
                session.CurrentQuestion.NextBetPrice = session.CurrentQuestion.Price;
                var player = session.Players.First(x => x.Id == UserId);
                player.MustMakeABet = true;
            }
            else if (question.IsSponsored)
            {
                session.DisplayingSponsoredMessage = true;
                session.Timer = new GameSessionTimer(3);
                session.UserAnsweringQuestion = UserId;
            }
            else
            {
                session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion + extraTime);
            }

            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.Timer,
                state.CurrentQuestion,
                state.UserSelectingQuestion,
                state.UserSelectingPlayer,
                state.UserMakingABet,
                state.Players,
                state.BetPrice,
                state.UserAnsweringQuestion,
                state.DisplayingSponsoredMessage
            });
        }
    }
}
