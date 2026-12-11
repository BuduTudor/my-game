namespace MyGame.Sessions.Contracts.Commands;

public class SelectPlayerCommand(Guid sessionId, Guid playerId)
{
    public Guid SessionId { get; } = sessionId;
    public Guid PlayerId { get; } = playerId;
}