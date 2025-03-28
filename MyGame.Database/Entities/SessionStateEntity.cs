namespace MyGame.Database.Entities;

public class SessionStateEntity
{
    public Guid SessionId { get; set; }
    public SessionEntity Session { get; set; }
    public string StateJson { get; set; } = string.Empty;
}
