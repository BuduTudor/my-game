using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

[JsonPolymorphic]
[JsonDerivedType(typeof(DisplayingSelectedQuestion))]
[JsonDerivedType(typeof(PlayerAdded))]
[JsonDerivedType(typeof(PlayerNotReady))]
[JsonDerivedType(typeof(PlayerReady))]
[JsonDerivedType(typeof(PlayerSelected))]
[JsonDerivedType(typeof(PlayerAnswering))]
[JsonDerivedType(typeof(PresentingRound))]
[JsonDerivedType(typeof(QuestionAnswered))]
[JsonDerivedType(typeof(QuestionSelected))]
[JsonDerivedType(typeof(QuestionSkipped))]
[JsonDerivedType(typeof(SelectingPlayer))]
[JsonDerivedType(typeof(SelectingQuestion))]
[JsonDerivedType(typeof(SessionPaused))]
[JsonDerivedType(typeof(SessionRestarted))]
[JsonDerivedType(typeof(SessionStarted))]
[JsonDerivedType(typeof(SessionUnpaused))]
[JsonDerivedType(typeof(UserConnected))]
[JsonDerivedType(typeof(UserDisconnected))]
[JsonDerivedType(typeof(UserJoined))]
[JsonDerivedType(typeof(PlayerWantsToAnswerQuestion))]
[JsonDerivedType(typeof(DisplayingFinalResults))]
[JsonDerivedType(typeof(DisplayingQuestionAnswer))]
[JsonDerivedType(typeof(SecretQuestionSelected))]
[JsonDerivedType(typeof(QuestionPriceChosen))]
[JsonDerivedType(typeof(ChoosingQuestionPrice))]
[JsonDerivedType(typeof(NoRiskQuestionSelected))]
[JsonDerivedType(typeof(QuestionFinished))]
[JsonDerivedType(typeof(PlayerHasSentWrittenAnswer))]
[JsonDerivedType(typeof(PlayerScoreChanged))]
public abstract class Event
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [JsonPropertyName("sessionId")]
    public Guid SessionId { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}