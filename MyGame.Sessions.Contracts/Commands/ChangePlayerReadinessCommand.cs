namespace MyGame.Sessions.Contracts.Commands;

public class ChangePlayerReadinessCommand(Guid sessionId)
{
    public Guid SessionId { get; } = sessionId;
}