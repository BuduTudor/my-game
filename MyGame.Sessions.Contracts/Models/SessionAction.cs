namespace MyGame.Sessions.Contracts.Models;

public class SessionAction
{
    public SessionActionKind Kind { get; set; }
    public Guid? Actor { get; set; }
    public Guid? Target { get; set; }
    public DateTimeOffset? LastIntentAt { get; set; }
}
