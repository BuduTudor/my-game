namespace MyGame.Sessions.Contracts.Commands;

public class StartSessionCommand(Guid sessionId)
{
    public Guid SessionId { get; } = sessionId;
}