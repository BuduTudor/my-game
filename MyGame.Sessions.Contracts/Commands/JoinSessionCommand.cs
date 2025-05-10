using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class JoinSessionCommand(Guid sessionId) : ICommand<bool>
{
    public Guid SessionId { get; } = sessionId;
}
