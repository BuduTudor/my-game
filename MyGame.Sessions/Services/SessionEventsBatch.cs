using MyGame.Sessions.Contracts.Events;

namespace MyGame.Sessions.Services;

public record SessionEventsBatch(
    Guid SessionId,
    Event[] Events,
    string GameStateJson,
    string StateName,
    int CurrentRound,
    DateTimeOffset? LastEventOccurredAt,
    bool IsFinished);
