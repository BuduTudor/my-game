namespace MyGame.Sessions.Contracts.Commands;

public class PassQuestionCommand(Guid sessionId)
{
    public Guid SessionId { get; } = sessionId;
}