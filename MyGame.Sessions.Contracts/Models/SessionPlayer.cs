namespace MyGame.Sessions.Contracts.Models;

public class SessionPlayer : SessionParticipant
{
    public bool IsReady { get; set; }
    public int Score { get; set; }
    public bool HasIntention { get; set; }
    public bool Tried { get; set; }
    public bool PassedBet { get; set; }
    public bool Passed { get; set; }
    public int? BetAmount { get; set; }
    public bool FullSend { get; set; }
    public int? ChosenOption { get; set; }
    public string? WrittenAnswer { get; set; }
    public string? PointAnswer { get; set; }
    public bool? AnswerCorrect { get; set; }

    public void ClearQuestionStatus()
    {
        HasIntention = false;
        Tried = false;
        PassedBet = false;
        Passed = false;
        BetAmount = null;
        FullSend = false;
        ChosenOption = null;
        WrittenAnswer = null;
        PointAnswer = null;
        AnswerCorrect = null;
    }
}