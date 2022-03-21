namespace MyGame.Api.Models
{
    public class GameStateQuestionContent
    {
        public Guid Id { get; set; }
        public List<GameStateQuestionMediaPart> QuestionParts { get; set; } = new List<GameStateQuestionMediaPart>();
        public GameStateQuestionMediaPart? AnswerMedia { get; set; }
        public string? Answer { get; set; }
        public int Price { get; set; }
        public string? ThemeName { get; set; }
        public bool IsSpecial { get; set; }
        public string? Comments { get; set; }
    }
}
