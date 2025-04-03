namespace MyGame.Sessions.Contracts.Models;

public class GameSessionTheme
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsRemoved { get; set; }
    public string? Comments { get; set; }
    public List<GameSessionQuestion> Questions { get; set; } = new List<GameSessionQuestion>();
}
