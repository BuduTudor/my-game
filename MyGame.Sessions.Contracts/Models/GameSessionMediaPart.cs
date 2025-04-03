using MyGame.Packages.Contracts.Models;

namespace MyGame.Sessions.Contracts.Models;

public class GameSessionMediaPart
{
    public string? Content { get; set; } = string.Empty;
    public QuestionMediaType MediaType { get; set; }
    public int? Length { get; set; }
}
