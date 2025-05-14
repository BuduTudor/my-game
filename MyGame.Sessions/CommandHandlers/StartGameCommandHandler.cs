using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class StartGameCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<StartGameCommand>
{
    public async ValueTask<Unit> Handle(StartGameCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null ||
            session.Showman.Id != userContext.Id ||
            session.Players.Count == 0) return Unit.Value;
        
        session.IsStarted = true;
        session.PresentingRound = true;
        session.Timer = new GameSessionTimer(8);
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.IsStarted,
            state.PresentingRound,
            state.Timer
        });
        
        return Unit.Value;
    }
}