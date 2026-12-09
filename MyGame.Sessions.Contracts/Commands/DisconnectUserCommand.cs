using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class DisconnectUserCommand(Guid sessionId, Guid userId)
{
    public Guid UserId { get; } = userId;
}
