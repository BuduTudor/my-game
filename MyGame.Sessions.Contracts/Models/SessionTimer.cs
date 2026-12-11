namespace MyGame.Sessions.Contracts.Models;

public class SessionTimer
{
    public required DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? PausedAt { get; set; }
    public required double RemainingDuration { get; set; }
    public required double TotalDuration { get; set; }

    public void Pause()
    {
        PausedAt = DateTimeOffset.UtcNow;
        RemainingDuration -= (DateTime.UtcNow - StartedAt).TotalMilliseconds;
    }
    
    public void Unpause()
    {
        PausedAt = null;
        StartedAt = DateTimeOffset.UtcNow.AddMilliseconds(250);
    }

    public static SessionTimer Create(TimeSpan duration) => new()
    {
        StartedAt = DateTimeOffset.UtcNow.AddMilliseconds(250),
        RemainingDuration = duration.TotalMilliseconds,
        TotalDuration = duration.TotalMilliseconds
    };

    public bool IsExpired()
    {
        return PausedAt == null && (DateTimeOffset.UtcNow - StartedAt).TotalMilliseconds > RemainingDuration;
    }
}