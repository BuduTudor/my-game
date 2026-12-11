using System.Threading.Channels;
using MyGame.Packages.Contracts.Models;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

public class Session(Guid sessionId, SessionGameState gameState, Package package, GameSessionRules rules)
{
    public Guid Id { get; } = sessionId;
    public ISessionState State { get; set; } = new SessionNotStartedState();
    public Package Package { get; set; } = package;
    public GameSessionRules Rules { get; } = rules;
    public SessionGameState GameState { get; } = gameState;
    public HashSet<Guid> RemainingQuestions { get; set; } = new();

    public Channel<SessionCommandEnvelope> Commands { get; } = Channel.CreateUnbounded<SessionCommandEnvelope>();

    private readonly Queue<Event> _events = [];

    public void AddEvent(Event @event)
    {
        @event.SessionId = Id;
        _events.Enqueue(@event);
        GameState.LastEventOccurredAt = @event.CreatedAt;
    }
    
    public bool HasUncommittedEvents() => _events.Count != 0;

    public IEnumerable<Event> GetUncommittedEvents()
    {
        while (_events.TryDequeue(out var @event)) yield return @event;
    }

    public void CancelPendingCommands()
    {
        while (Commands.Reader.TryRead(out var envelope))
        {
            envelope.Response?.TrySetCanceled();
        }
    }

    public bool CanExecuteAction(Guid userId)
    {
        return GameState.Showman.Id == userId || GameState.CurrentActionParticipants.Any(x => x.Id == userId);
    }

    public void TransitionToNextRound()
    {
        if (GameState.CurrentRound + 1 > Package.Rounds.Count) return;

        GameState.CurrentRound++;
        GameState.AnsweredQuestions.Clear();
        GameState.FinishedThemes.Clear();
        RemainingQuestions = Package
            .Rounds[GameState.CurrentRound - 1]
            .Themes
            .SelectMany(x => x.Questions.Select(y => y.Id))
            .Except(GameState.AnsweredQuestions)
            .ToHashSet();
    }
}