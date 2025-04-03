namespace MyGame.Sessions.Contracts.Models;

public class GameStateRound
{
    public string Name { get; set; } = string.Empty;
    public int Index { get; set; }
    public bool IsFinal { get; set; }
    public List<GameStateRoundTheme> Themes { get; set; } = new List<GameStateRoundTheme>();
}
