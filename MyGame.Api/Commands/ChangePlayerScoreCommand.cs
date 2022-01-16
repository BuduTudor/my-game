namespace MyGame.Api.Commands
{
    public class ChangePlayerScoreCommand
    {
        public Guid UserId { get; set; }
        public Guid PlayerId { get; set; }
        public int Score { get; set; }
    }
}
