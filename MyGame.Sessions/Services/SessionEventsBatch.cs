using MyGame.Sessions.Contracts.Events;

namespace MyGame.Sessions.Services;

public record SessionEventsBatch(
    Guid SessionId,
    Event[] Events,
    string GameStateJson,
    string StateName,
    int CurrentRound,
    int MaximumNumberOfPlayers,
    DateTimeOffset? LastEventOccurredAt,
    bool IsFinished);
