using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class RestartGameCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}