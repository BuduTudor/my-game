using MyGame.Database.Entities;
using MyGame.Packages.Contracts.Models;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

public class Session(SessionGameState gameState, Package package, GameSessionRules rules)
{
    public Guid Id { get; } = gameState.Id;
    public ISessionState State { get; set; } = new SessionNotStartedState();
    public Package Package { get; set; } = package;
    public GameSessionRules Rules { get; } = rules;
    public SessionGameState GameState { get; } = gameState;

    private readonly Queue<Event> _events = [];

    public void AddEvent(Event @event)
    {
        @event.SessionId = Id;
        _events.Enqueue(@event);
        GameState.LastEventOccurredAt = @event.CreatedAt;
    }
    
    public bool HasUncommitedEvents() => _events.Count != 0;
    
    public IEnumerable<Event> GetUncommitedEvents()
    {
        while (_events.TryDequeue(out var @event)) yield return @event;
    }

    public bool CanExecuteAction(Guid userId)
    {
        return GameState.Showman.Id == userId || GameState.CurrentActionParticipants.Any(x => x.Id == userId);
    }
}