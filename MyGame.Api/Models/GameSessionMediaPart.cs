using MyGame.Packages.Models;

namespace MyGame.Api.Models;

public class GameSessionMediaPart
{
    public string? Content { get; set; } = string.Empty;
    public QuestionMediaType MediaType { get; set; }
    public int? Length { get; set; }
}
