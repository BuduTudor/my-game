namespace MyGame.Database.Entities;

public class SessionEntity
{
    public Guid Id { get; set; }
    public Guid PackageId { get; set; }
    public PackageEntity Package { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? FinishedAt { get; set; }
    public int MaximumNumberOfPlayers { get; set; }
    public int CurrentRound { get; set; }
    public int TotalRounds { get; set; }
    public Guid ShowmanId { get; set; }
    public UserEntity Showman { get; set; } = null!;
    public ICollection<UserEntity> Players { get; set; } = [];
    public SessionGameStateEntity GameState { get; set; } = null!;
}
