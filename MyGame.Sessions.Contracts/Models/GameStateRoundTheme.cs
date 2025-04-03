namespace MyGame.Sessions.Contracts.Models;

public class GameStateRoundTheme
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsRemoved { get; set; }
    public List<GameStateRoundThemeQuestion> Questions { get; set; } = new List<GameStateRoundThemeQuestion>();
}
