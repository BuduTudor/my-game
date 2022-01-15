namespace MyGame.Api.Models
{
    public class GameSessionQuestion
    {
        public Guid Id { get; set; }
        public int Price { get; set; }
        public string? QuestionContent { get; set; }
        public QuestionMediaType? QuestionMediaType { get; set; }
        public int? QuestionContentLength { get; set; }
        public string? Answer { get; set; }
        public string? AnswerContent { get; set; }
        public QuestionMediaType? AnswerMediaType { get; set; }
        public int? AnswerContentLength { get; set; }
        public bool IsAuction { get; set; }
        public bool IsSecretQuestion { get; set; }
        public bool IsComplete { get; set; }
    }
}