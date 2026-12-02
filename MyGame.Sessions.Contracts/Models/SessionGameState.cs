using MyGame.Packages.Contracts.Models;

namespace MyGame.Sessions.Contracts.Models;

public class SessionGameState
{
    public Guid Id { get; set; }
    public SessionParticipant Showman { get; set; } = new();
    public ICollection<SessionPlayer> Players { get; set; } = [];
    public int MaximumNumberOfPlayers { get; set; } = 1;
    public SessionRunningState RunningState { get; set; } = SessionRunningState.NotStarted;
    public HashSet<SessionActionParticipant> CurrentActionParticipants { get; set; } = [];
    public SessionTimer Timer { get; set; } = SessionTimer.Create(0);
    public SessionPlayAreaState PlayAreaState { get; set; } = SessionPlayAreaState.Empty;
    public int CurrentRound { get; set; }
    public int TotalRounds { get; set; } = 1;
    public SessionRound Round { get; set; } = new();
    public Guid NextActionExecutedBy { get; set; }
    public PackageQuestion? CurrentQuestion { get; set; }
    public DateTimeOffset? LastEventOccurredAt { get; set; }
}