namespace MyGame.Sessions.Contracts.Events;

public class PlayerReady : Event
{
    public Guid PlayerId { get; set; }
}