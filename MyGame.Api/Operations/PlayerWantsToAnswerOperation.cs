using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class PlayerWantsToAnswerOperation : IGameSessionOperation
    {
        private static readonly object _mutex = new object();

        public PlayerWantsToAnswerOperation(Guid userId)
        {
            UserId = userId;
        }

        public Guid UserId { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.CurrentQuestion == null ||
                session.Showman.Id == UserId ||
                session.PausedAt != null ||
                session.UserAnsweringQuestion != null ||
                session.UserMakingABet != null ||
                session.IsFinalRound ||
                session.WrongAnswers.Any(x => x == UserId)) return;

            lock (_mutex)
            {
                if (session.UserAnsweringQuestion == null)
                {
                    session.UserAnsweringQuestion = UserId;
                    session.RequiresSave = true;
                }
            }

            if (session.UserAnsweringQuestion == UserId)
            {
                session.Timer?.Pause();
                session.PreviousTimer = session.Timer;
                session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
                session.RequiresSave = true;

                await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
                {
                    state.UserAnsweringQuestion,
                    state.Timer
                });
            }
        }
    }
}
