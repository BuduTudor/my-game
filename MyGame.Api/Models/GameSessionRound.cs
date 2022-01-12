namespace MyGame.Api.Models
{
    public class GameSessionRound
    {
        public string Name { get; set; }
        public int Index { get; set; }
        public List<GameSessionTheme> Themes { get; set; } = new List<GameSessionTheme>();
        public bool IsFinal { get; set; } = false;
    }
}
