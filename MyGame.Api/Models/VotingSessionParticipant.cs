namespace MyGame.Api.Models;

public class VotingSessionParticipant
{
    public Guid Id { get; set; }
    public string NickName { get; set; } = string.Empty;
    public string? Avatar { get; set; }
}
