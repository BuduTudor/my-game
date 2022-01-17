namespace MyGame.Api.Commands
{
    public class GameSessionFinaleBetCommand
    {
        public Guid UserId { get; set; }
        public int BetPrice { get; set; }
    }
}
