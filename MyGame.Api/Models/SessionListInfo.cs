namespace MyGame.Api.Models
{
    public class SessionListInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? FinishedOn { get; set; }
        public int MaximumNumberOfPlayers { get; set; }
        public int CurrentRound { get; set; }
        public int TotalRounds { get; set; }
        public string Showman { get; set; } = string.Empty;
        public ICollection<string> Players { get; set; } = new List<string>();
        public bool CanJoin { get; set; }
    }
}
