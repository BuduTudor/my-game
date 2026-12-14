namespace MyGame.Sessions.Contracts.Commands;

public class ChangePlayerScoreCommand(Guid sessionId, Guid playerId, int score)
{
    public Guid SessionId { get; } = sessionId;
    public Guid PlayerId { get; } = playerId;
    public int Score { get; } = score;
}
