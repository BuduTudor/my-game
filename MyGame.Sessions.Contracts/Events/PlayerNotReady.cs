namespace MyGame.Sessions.Contracts.Events;

public class PlayerNotReady : Event
{
    public Guid PlayerId { get; set; }
}