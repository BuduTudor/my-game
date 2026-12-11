namespace MyGame.Sessions.Contracts.Commands;

public class RestartGameCommand(Guid sessionId)
{
    public Guid SessionId { get; } = sessionId;
}