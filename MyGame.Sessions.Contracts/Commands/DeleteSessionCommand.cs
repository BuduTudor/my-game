using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class DeleteSessionCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}
