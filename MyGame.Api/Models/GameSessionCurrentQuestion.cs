namespace MyGame.Api.Models
{
    public class GameSessionCurrentQuestion
    {
        public Guid Id { get; set; }
        public Guid SelectedBy { get; set; }
        public int Price { get; set; }
        public int NextBetPrice { get; set; }
        public string? QuestionContent { get; set; }
        public QuestionMediaType? QuestionMediaType { get; set; }
        public int? QuestionContentLength { get; set; }
        public string? Answer { get; set; }
        public string? AnswerContent { get; set; }
        public QuestionMediaType? AnswerMediaType { get; set; }
        public int? AnswerContentLength { get; set; }
        public string? ThemeName { get; set; }
        public bool IsSecretQuesiton { get; set; }
        public bool IsAuction { get; set; }
    }
}
