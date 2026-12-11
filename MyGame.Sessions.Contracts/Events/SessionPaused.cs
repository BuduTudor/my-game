namespace MyGame.Sessions.Contracts.Events;

public class SessionPaused : Event
{
    public Guid PausedBy { get; set; }
}