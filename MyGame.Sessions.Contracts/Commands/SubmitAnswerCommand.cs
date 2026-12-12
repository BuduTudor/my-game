namespace MyGame.Sessions.Contracts.Commands;

public class SubmitAnswerCommand(Guid sessionId, int? option, string? text)
{
    public Guid SessionId { get; } = sessionId;
    public int? Option { get; } = option;
    public string? Text { get; } = text;
}
