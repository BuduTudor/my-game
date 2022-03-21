namespace MyGame.Api.Models
{
    public class GameSessionQuestion
    {
        public Guid Id { get; set; }
        public int Price { get; set; }
        public int DisplayPrice { get; set; }
        public List<GameSessionMediaPart> QuestionParts { get; set; } = new List<GameSessionMediaPart>();
        public string? Answer { get; set; }
        public List<GameSessionMediaPart> AnswerParts { get; set; } = new List<GameSessionMediaPart>();
        public bool IsAuction { get; set; }
        public bool IsSponsored { get; set; }
        public bool IsSecretQuestion { get; set; }
        public string? SecretQuestionTheme { get; set; }
        public bool IsComplete { get; set; }
        public string? Comments { get; set; }
    }
}