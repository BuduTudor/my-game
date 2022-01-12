namespace MyGame.Api.Models
{
    public class GameSessionTheme
    {
        public string Name { get; set; }
        public List<GameSessionQuestion> Questions { get; set; } = new List<GameSessionQuestion>();
    }
}
