using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class SelectPlayerCommand(Guid sessionId, Guid playerId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
    public Guid PlayerId { get; } = playerId;
}