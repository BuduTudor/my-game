namespace MyGame.Sessions.Contracts.Models;

public class SessionRepresentation
{
    public GameStateParticipant Showman { get; set; } = new();
    public ICollection<GameStateParticipant> Players { get; set; } = new List<GameStateParticipant>();
}