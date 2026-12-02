using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class BaseSessionCommandHandler<TCommand>(
    IGameSessionStorage gameSessionStorage,
    IUserContext userContext) : ICommandHandler<TCommand> where TCommand : BaseSessionCommand
{
    public ValueTask<Unit> Handle(TCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null) return ValueTask.FromResult(Unit.Value);
        
        session.State.HandleCommand(session, command, userContext);
        
        return ValueTask.FromResult(Unit.Value);
    }
}