namespace MyGame.Api.Models
{
    public class GameSessionCurrentQuestion
    {
        public Guid Id { get; set; }
        public Guid SelectedBy { get; set; }
        public int Price { get; set; }
        public int NextBetPrice { get; set; }
        public List<GameSessionMediaPart> QuestionParts { get; set; } = new List<GameSessionMediaPart>();
        public string? Answer { get; set; }
        public List<GameSessionMediaPart> AnswerParts { get; set; } = new List<GameSessionMediaPart>();
        public string? ThemeName { get; set; }
        public bool IsSecretQuestion { get; set; }
        public string? SecretQuestionTheme { get; set; }
        public bool IsAuction { get; set; }
        public bool MustFullSend { get; set; }
        public bool IsSponsored { get; set; }
        public string? Comments { get; set; }
    }
}
