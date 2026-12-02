namespace MyGame.Database.Entities;

public class SessionEventEntity
{
    public required Guid Id { get; set; }
    public required Guid SessionId { get; set; }
    public SessionEntity Session { get; set; } = null!;
    public required string Name { get; set; }
    public required string Data { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}