namespace MyGame.Sessions.Contracts.Models;

public class SessionGameState
{
    public SessionParticipant Showman { get; set; } = new();
    public ICollection<SessionPlayer> Players { get; set; } = [];
    public int MaximumNumberOfPlayers { get; set; } = 1;
    public SessionRunningState RunningState { get; set; } = SessionRunningState.NotStarted;
    public HashSet<SessionActionParticipant> CurrentActionParticipants { get; set; } = [];
    public HashSet<Guid> CurrentActionSelectablePlayers { get; set; } = [];
    public SessionTimer Timer { get; set; } = SessionTimer.Create(TimeSpan.Zero);
    public SessionPlayAreaState PlayAreaState { get; set; } = SessionPlayAreaState.Empty;
    public SessionActionState ActionState { get; set; } = SessionActionState.None;
    public int CurrentRound { get; set; }
    public Guid? CurrentQuestion { get; set; }
    public HashSet<Guid> AnsweredQuestions { get; set; } = new();
    public HashSet<Guid> FinishedThemes { get; set; } = new();
    public Guid? NextActionExecutedBy { get; set; }
    public DateTimeOffset? LastEventOccurredAt { get; set; }
}