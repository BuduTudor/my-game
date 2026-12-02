using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class BaseSessionCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}