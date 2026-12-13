namespace MyGame.Sessions.Contracts.Models;

public class SessionParticipant
{
    public Guid Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public bool IsDisconnected { get; set; }
}