namespace MyGame.Sessions.Contracts.Responses;

public class SessionDetailsPlayer
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Avatar { get; set; }
}