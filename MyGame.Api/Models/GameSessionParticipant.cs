namespace MyGame.Api.Models
{
    public class GameSessionParticipant
    {
        public Guid Id { get; set; }
        public int CurrentScore { get; set; } = 0;
        public string? Avatar { get; set; }
        public string NickName { get; set; } = string.Empty;
        public bool IsDisconnected { get; set; }
        public bool IsReady { get; set; }
        public int? BetPrice { get; set; }
        public bool BetHidden { get; set; }
        public bool IsFullSend { get; set; }
        public bool MustFullSend { get; set; }
        public bool PassOnBet { get; set; }
        public bool MustMakeABet { get; set; }
        public int? FinalRoundBet { get; set; }
        public string? FinalRoundAnswer { get; set; }
        public bool DecisionTakenInFinale { get; set; }
    }
}
