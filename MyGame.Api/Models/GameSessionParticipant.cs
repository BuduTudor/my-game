namespace MyGame.Api.Models
{
    public class GameSessionParticipant
    {
        public Guid Id { get; set; }
        public int CurrentScore { get; set; } = 0;
        public string? Avatar { get; set; }
        public string NickName { get; set; } = String.Empty;
        public bool IsDisconnected { get; set; }
        public bool IsReady { get; set; }
    }
}
