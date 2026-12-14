namespace MyGame.Sessions.Contracts.Models;

public class SessionGameState
{
    public SessionParticipant Showman { get; set; } = new();
    public ICollection<SessionPlayer> Players { get; set; } = [];
    public int MaximumNumberOfPlayers { get; set; } = 1;
    public SessionRunningState RunningState { get; set; } = SessionRunningState.NotStarted;
    public SessionAction Action { get; set; } = new();
    public SessionTimer Timer { get; set; } = SessionTimer.Create(TimeSpan.Zero);
    public SessionTimer? PreviousTimer { get; set; }
    public SessionPlayAreaState PlayAreaState { get; set; } = SessionPlayAreaState.Empty;
    public int CurrentRound { get; set; }
    public Guid? CurrentQuestion { get; set; }
    public int? QuestionPrice { get; set; }
    public HashSet<Guid> AnsweredQuestions { get; set; } = new();
    public HashSet<Guid> FinishedThemes { get; set; } = new();
    public DateTimeOffset? LastEventOccurredAt { get; set; }
}
