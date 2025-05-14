using Mediator;
using MyGame.Database;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.GameLogicCommands;

public class StartCheckingFinaleAnswersCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;

    public async Task Execute(GameSession session, MyGameContext context, IGameStateSender stateSender)
    {
        session.AnsweringFinalRound = false;
        session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
        session.UserAwaitingFinaleDecision = session.GetNextFinaleUser();
        session.RequiresSave = true;

        await stateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.AnsweringFinalRound,
            state.Timer,
            state.UserAwaitingFinaleDecision,
            state.Players
        });
    }
}
