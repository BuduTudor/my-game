namespace MyGame.Api.Models
{
    public class GameStateRoundTheme
    {
        public string Name { get; set; }
        public List<GameStateRoundThemeQuestion> Questions { get; set; } = new List<GameStateRoundThemeQuestion>();
    }
}
