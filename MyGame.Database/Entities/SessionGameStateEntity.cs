namespace MyGame.Database.Entities;

public class SessionGameStateEntity
{
    public Guid SessionId { get; set; }
    public SessionEntity Session { get; set; } = new();
    public string Name { get; set; } = string.Empty;
    public string Json { get; set; } = string.Empty;
}
