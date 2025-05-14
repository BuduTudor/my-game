using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class PauseGameCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<PauseGameCommand>
{
    public async ValueTask<Unit> Handle(PauseGameCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null || session.Showman.Id != userContext.Id || session.Players.All(x => x.Id != userContext.Id))
            return Unit.Value;
        
        if (session.PausedAt == null)
        {
            session.PausedAt = DateTime.UtcNow;
            session.Timer?.Pause();
        }
        else
        {
            session.PausedAt = null;
            session.Timer?.Unpause();
        }

        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.IsPaused,
            state.Timer
        });
        
        return Unit.Value;
    }
}