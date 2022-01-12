namespace MyGame.Api.Models
{
    public class GameStateRound
    {
        public string Name { get; set; }
        public int Index { get; set; }
        public bool IsFinal { get; set; }
        public List<GameStateRoundTheme> Themes { get; set; } = new List<GameStateRoundTheme>();
    }
}
