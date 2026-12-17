using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Models;

public class PackageQuestion
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [JsonPropertyName("questionType")]
    public QuestionType QuestionType { get; set; }
    
    [JsonPropertyName("answerType")]
    public AnswerType AnswerType { get; set; } = AnswerType.Text;
    
    [JsonPropertyName("answerDeviation")]
    public double? AnswerDeviation { get; set; }

    [JsonPropertyName("selectionType")]
    public QuestionSelectionMode SelectionMode { get; set; } = QuestionSelectionMode.ExceptCurrent;
    
    [JsonPropertyName("answerOptions")]
    public List<AnswerOption> AnswerOptions { get; set; } = [];

    [JsonPropertyName("displayPrice")]
    public int DisplayPrice { get; init; }
    
    [JsonPropertyName("priceNumberSetCalculation")]
    public QuestionPriceNumberSet? PriceNumberSet { get; init; }
    
    [JsonPropertyName("theme")]
    public string? Theme { get; init; }
    
    [JsonPropertyName("comments")]
    public string? Comments { get; set; }
    
    [JsonPropertyName("questionItems")]
    public List<QuestionItem> QuestionItems { get; set; } = [];
    
    [JsonPropertyName("answerItems")]
    public List<QuestionItem> AnswerItems { get; set; } = [];

    [JsonPropertyName("rightAnswerSource")]
    public RightAnswerSource RightAnswerSource { get; set; } = RightAnswerSource.RightAnswerValue;
    
    [JsonPropertyName("rightAnswer")]
    public string? RightAnswer { get; set; }

    public int GetQuestionDuration()
    {
        return QuestionItems.Count == 0 ? 0 : QuestionItems.Sum(x => x.Duration);
    }
    
    public int GetAnswerDuration()
    {
        return AnswerItems.Count == 0 ? 0 : AnswerItems.Sum(x => x.Duration);
    }
    
    public bool IsForAll() => QuestionType is QuestionType.ForAll or QuestionType.WithStakeForAll;
}
