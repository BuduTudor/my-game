using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class AddSessionCommand(Guid sessionId, object command) : ICommand
{
    public Guid SessionId { get; } = sessionId;
    public object Command { get; } = command;
}