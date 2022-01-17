namespace MyGame.Api.Commands
{
    public class GameSessionFinaleAnswerCommand
    {
        public Guid UserId { get; set; }
        public string Answer { get; set; } = String.Empty;
    }
}
