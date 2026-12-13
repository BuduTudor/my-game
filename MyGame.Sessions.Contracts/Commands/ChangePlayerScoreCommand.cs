namespace MyGame.Sessions.Contracts.Commands;

public class ChangePlayerScoreCommand
{
    public Guid SessionId { get; set; }
    public Guid PlayerId { get; set; }
    public int Score { get; set; }
}
