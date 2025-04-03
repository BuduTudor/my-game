namespace MyGame.Sessions.Contracts.Commands;

public class GameSessionFinaleBetCommand
{
    public Guid UserId { get; set; }
    public int BetPrice { get; set; }
}
