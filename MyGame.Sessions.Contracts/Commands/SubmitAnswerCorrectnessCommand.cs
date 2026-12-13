namespace MyGame.Sessions.Contracts.Commands;

public class SubmitAnswerCorrectnessCommand(Guid sessionId, bool isCorrect)
{
    public Guid SessionId { get; } = sessionId;
    public bool IsCorrect { get; } = isCorrect;
}