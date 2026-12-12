namespace MyGame.Sessions.Contracts.Models;

public class SessionPlayer : SessionParticipant
{
    public bool HasIntention { get; set; }
    public bool Tried { get; set; }
    public bool PassedBet { get; set; }
    public int? BetAmount { get; set; }
    public bool FullSend { get; set; }
    public int? ChosenOption { get; set; }
    public string? WrittenAnswer { get; set; }
}
