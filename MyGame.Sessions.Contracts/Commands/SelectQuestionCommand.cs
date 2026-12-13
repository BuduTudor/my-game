namespace MyGame.Sessions.Contracts.Commands;

public class SelectQuestionCommand(Guid sessionId, Guid questionId)
{
    public Guid SessionId { get; } = sessionId;
    public Guid QuestionId { get; } = questionId;
}