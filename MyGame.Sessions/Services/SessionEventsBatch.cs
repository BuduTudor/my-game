using MyGame.Sessions.Contracts.Events;

namespace MyGame.Sessions.Services;

public record SessionEventsBatch(Guid SessionId, Event[] Events);