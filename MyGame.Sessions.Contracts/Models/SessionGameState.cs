namespace MyGame.Sessions.Contracts.Models;

public class SessionGameState
{
    public SessionParticipant Showman { get; set; } = new();
    public ICollection<SessionPlayer> Players { get; set; } = [];
    public int MaximumNumberOfPlayers { get; set; } = 1;
    public SessionRunningState RunningState { get; set; } = SessionRunningState.NotStarted;
    public SessionAction Action { get; set; } = new();
    public SessionTimer Timer { get; set; } = SessionTimer.Create(TimeSpan.Zero);
    public SessionPlayAreaState PlayAreaState { get; set; } = SessionPlayAreaState.Empty;
    public int CurrentRound { get; set; }
    public Guid? CurrentQuestion { get; set; }
    public HashSet<Guid> AnsweredQuestions { get; set; } = new();
    public HashSet<Guid> FinishedThemes { get; set; } = new();
    public DateTimeOffset? LastEventOccurredAt { get; set; }

    public void ClearQuestionStatus()
    {
        foreach (var player in Players)
        {
            player.HasIntention = false;
            player.Tried = false;
            player.PassedBet = false;
            player.BetAmount = null;
            player.FullSend = false;
            player.ChosenOption = null;
            player.WrittenAnswer = null;
        }
    }
}
