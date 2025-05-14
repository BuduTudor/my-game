using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class ChangeUserReadinessCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}