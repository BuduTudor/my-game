namespace MyGame.Sessions.Contracts.Commands;

public class SkipCurrentQuestionCommand(Guid sessionId)
{
    public Guid SessionId { get; } = sessionId;
}