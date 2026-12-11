namespace MyGame.Sessions.Contracts.Commands;

public class PauseSessionCommand(Guid sessionId)
{
    public Guid SessionId { get; } = sessionId;
}