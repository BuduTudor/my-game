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
            if (question == null || theme == null) return;

            session.CurrentQuestion = question.ToCurrentQuestion(theme, UserId);
            session.UserSelectingQuestion = null;
            session.LastQuestionSelectedBy = UserId;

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
            else
            {
                session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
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
                state.BetPrice
            });
        }
    }
}
