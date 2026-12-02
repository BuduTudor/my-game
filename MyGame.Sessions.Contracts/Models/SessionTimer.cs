namespace MyGame.Sessions.Contracts.Models;

public class SessionTimer
{
    public required DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? PausedAt { get; set; }
    public required double TotalDuration { get; set; }

    public void Pause()
    {
        PausedAt = DateTimeOffset.UtcNow;
        TotalDuration -= (PausedAt.Value - StartedAt).TotalSeconds;
    }
    
    public void Unpause()
    {
        PausedAt = null;
        StartedAt = DateTimeOffset.UtcNow.AddMilliseconds(250);
    }

    public static SessionTimer Create(double duration) => new()
    {
        StartedAt = DateTimeOffset.UtcNow.AddMilliseconds(250),
        TotalDuration = duration
    };

    public bool IsExpired()
    {
        return PausedAt == null && (DateTimeOffset.UtcNow - StartedAt).TotalSeconds > TotalDuration;
    }
}