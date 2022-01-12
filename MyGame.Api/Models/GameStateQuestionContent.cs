namespace MyGame.Api.Models
{
    public class GameStateQuestionContent
    {
        public Guid Id { get; set; }
        public string? QuestionMediaType { get; set; }
        public string? QuestionContent { get; set; }
        public string? AnswerMediaType { get; set; }
        public string? AnswerContent { get; set; }
        public string? Answer { get; set; }
        public int Price { get; set; }
        public string? ThemeName { get; set; }
    }
}
