using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Models;

public class PackageQuestion
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("answer")]
    public string Answer { get; init; } = string.Empty;

    [JsonPropertyName("price")]
    public int Price { get; init; }

    [JsonPropertyName("displayPrice")]
    public int DisplayPrice { get; init; }

    [JsonPropertyName("isAuction")]
    public bool IsAuction { get; init; }

    [JsonPropertyName("isSponsored")]
    public bool IsSponsored { get; init; }

    [JsonPropertyName("isSecretQuestion")]
    public bool IsSecretQuestion { get; init; }

    [JsonPropertyName("secretQuestionTheme")]
    public string? SecretQuestionTheme { get; init; }

    [JsonPropertyName("comments")]
    public string? Comments { get; set; }

    [JsonPropertyName("questionParts")]
    public List<PackageQuestionPart> QuestionParts { get; } = [];

    [JsonPropertyName("answerParts")]
    public List<PackageQuestionPart> AnswerParts { get; } = [];
}
