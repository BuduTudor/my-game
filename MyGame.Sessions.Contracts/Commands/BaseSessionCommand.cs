using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class BaseSessionCommand(Guid sessionId)
{
    public Guid SessionId { get; } = sessionId;
}

public class BaseSessionCommand<T>(Guid sessionId) : BaseSessionCommand(sessionId), ICommand<T>;