using MyGame.Database;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Operations;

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
