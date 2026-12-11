namespace MyGame.Sessions.Contracts.Commands;

public class UnpauseSessionCommand(Guid sessionId)
{
    public Guid SessionId { get; } = sessionId;
}