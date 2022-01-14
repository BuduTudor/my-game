namespace MyGame.Api.Commands
{
    public class GameSessionBetCommand
    {
        public Guid UserId { get; set; }
        public int Amount { get; set; }
        public bool IsPass { get; set; }
        public bool IsFullSend { get; set; }
    }
}
