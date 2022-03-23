using MyGame.Api.Actions;
using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class SkipCurrentQuestionOperation : IGameSessionOperation
    {
        public SkipCurrentQuestionOperation(Guid userId)
        {
            UserId = userId;
        }

        public Guid UserId { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.PausedAt != null || session.CurrentQuestion == null) return;

            if (session.Showman.Id != UserId) return;

            if (session.UserAnsweringQuestion == null && session.DisplayingCorrectAnswer && !session.IsFinalRound)
            {
                await new NextQuestionTransitionAction().ExecuteAsync(session, coordinator);
                return;
            }

            session.UserAnsweringQuestion = null;
            await coordinator.ExecuteOperationAsync(session.Id, new SubmitAnswerCorrectnessOperation(UserId, false));
        }
    }
}
