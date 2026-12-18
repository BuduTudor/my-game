namespace MyGame.Sessions.Contracts.Commands;

public class SubmitAnswerCorrectnessCommand(Guid sessionId, bool isCorrect, double multiplier = 1)
{
    public Guid SessionId { get; } = sessionId;
    public bool IsCorrect { get; } = isCorrect;
    public double Multiplier { get; } = multiplier;
}