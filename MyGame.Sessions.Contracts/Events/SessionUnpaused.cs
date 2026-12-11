namespace MyGame.Sessions.Contracts.Events;

public class SessionUnpaused : Event
{
    public Guid UnpausedBy { get; set; }
}