namespace MyGame.Sessions.Contracts.Events;

public class PlayerSelected : Event
{
    public Guid PlayerId { get; set; }
    public Guid? SelectedBy { get; set; }
}