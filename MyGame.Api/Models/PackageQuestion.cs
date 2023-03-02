namespace MyGame.Api.Models;

public class PackageQuestion
{
    public Guid Id { get; set; }
    public string Answer { get; set; } = string.Empty;
    public int Price { get; set; }
    public int DisplayPrice { get; set; }
    public bool IsAuction { get; set; }
    public bool IsSponsored { get; set; }
    public bool IsSecretQuestion { get; set; }
    public string? SecretQuestionTheme { get; set; }
    public string? Comments { get; set; }
    public List<PackageQuestionPart> QuestionParts { get; set; } = new List<PackageQuestionPart>();
    public List<PackageQuestionPart> AnswerParts { get; set; } = new List<PackageQuestionPart>();
}
