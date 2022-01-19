using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class StartCheckingFinaleAnswersOperation : IGameSessionOperation
    {
        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            session.AnsweringFinalRound = false;
            session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
            session.UserAwaitingFinaleDecision = session.GetNextFinaleUser();
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.AnsweringFinalRound,
                state.Timer,
                state.UserAwaitingFinaleDecision,
                state.Players
            });
        }
    }
}
