using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class AddPlayerCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}