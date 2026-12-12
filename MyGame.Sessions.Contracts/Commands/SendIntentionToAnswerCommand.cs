namespace MyGame.Sessions.Contracts.Commands;

public class SendIntentionToAnswerCommand(Guid sessionId)
{
    public Guid SessionId { get; } = sessionId;
}