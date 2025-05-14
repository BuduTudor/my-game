using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class StartCheckingFinaleAnswersCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender) : ICommandHandler<StartCheckingFinaleAnswersCommand>
{
    public async ValueTask<Unit> Handle(StartCheckingFinaleAnswersCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null) return Unit.Value;
        
        session.AnsweringFinalRound = false;
        session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
        session.UserAwaitingFinaleDecision = session.GetNextFinaleUser();
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.AnsweringFinalRound,
            state.Timer,
            state.UserAwaitingFinaleDecision,
            state.Players
        });
        
        return Unit.Value;
    }
}