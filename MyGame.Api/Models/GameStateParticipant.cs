namespace MyGame.Api.Models
{
    public class GameStateParticipant
    {
        public Guid Id { get; set; }
        public int CurrentScore { get; set; } = 0;
        public string NickName { get; set; }
        public bool IsDisconnected { get; set; }
        public bool IsReady { get; set; }
        public int? BetPrice { get; set; }
        public bool IsFullSend { get; set; }
        public bool MustMakeABet { get; set; }
    }
}
