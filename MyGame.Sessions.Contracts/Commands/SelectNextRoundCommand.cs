namespace MyGame.Sessions.Contracts.Commands;

public class SelectNextRoundCommand(Guid sessionId)
{
    public Guid SessionId { get; } = sessionId;
}