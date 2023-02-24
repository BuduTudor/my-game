using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class StartCollectingFinaleAnswersOperation : IGameSessionOperation
    {
        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            session.BettingOnFinalRound = false;
            session.AnsweringFinalRound = true;
            session.UserRemovingTheme = null;
            var extraTime = session.CurrentQuestion.QuestionParts.Select(x => x.Length ?? 0).Sum();
            session.Timer = new GameSessionTimer(session.Rules.TimeToThinkOnFinalQuestion + extraTime);
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.AnsweringFinalRound,
                state.UserRemovingTheme,
                state.Timer,
                state.BettingOnFinalRound
            });
        }
    }
}
