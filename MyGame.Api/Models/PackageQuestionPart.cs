namespace MyGame.Api.Models;

public class PackageQuestionPart
{
    public string? Content { get; set; } = string.Empty;
    public QuestionMediaType MediaType { get; set; }
    public int? Duration { get; set; }
}
