namespace MyGame.Api.Commands
{
    public class GameSessionFinaleAnswerCommand
    {
        public Guid UserId { get; set; }
        public int BetPrice { get; set; }
        public string Answer { get; set; } = string.Empty;
    }
}
