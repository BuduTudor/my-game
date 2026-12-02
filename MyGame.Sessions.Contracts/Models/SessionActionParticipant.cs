namespace MyGame.Sessions.Contracts.Models;

public record SessionActionParticipant
{
    public Guid Id { get; set; }
    public bool Executed { get; set; }
}