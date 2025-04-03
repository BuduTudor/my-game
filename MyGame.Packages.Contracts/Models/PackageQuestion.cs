using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Models;

public class PackageQuestion
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("answer")]
    public string Answer { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public int Price { get; set; }

    [JsonPropertyName("displayPrice")]
    public int DisplayPrice { get; set; }

    [JsonPropertyName("isAuction")]
    public bool IsAuction { get; set; }

    [JsonPropertyName("isSponsored")]
    public bool IsSponsored { get; set; }

    [JsonPropertyName("isSecretQuestion")]
    public bool IsSecretQuestion { get; set; }

    [JsonPropertyName("secretQuestionTheme")]
    public string? SecretQuestionTheme { get; set; }

    [JsonPropertyName("comments")]
    public string? Comments { get; set; }

    [JsonPropertyName("questionParts")]
    public List<PackageQuestionPart> QuestionParts { get; set; } = [];

    [JsonPropertyName("answerParts")]
    public List<PackageQuestionPart> AnswerParts { get; set; } = [];
}
