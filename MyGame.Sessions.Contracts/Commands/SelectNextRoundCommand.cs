using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class SelectNextRoundCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}