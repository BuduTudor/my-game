using MyGame.Security.Contracts.Models;

namespace MyGame.Sessions.Contracts.Responses;

public class SessionDetails
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required SessionDetailsPlayer Showman { get; set; }
    public SessionDetailsPlayer[] Players { get; set; } = [];
    public int MaximumNumberOfPlayers { get; set; }
    public int CurrentRound { get; set; }
    public int TotalRounds { get; set; }
    public required string PackageName { get; set; }
}