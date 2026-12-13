namespace MyGame.Sessions.Contracts.Commands;

public class SubmitFinaleBetCommand
{
    public Guid SessionId { get; set; }
    public int BetPrice { get; set; }
}
