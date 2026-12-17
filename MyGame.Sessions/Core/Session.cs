using System.Threading.Channels;
using MyGame.Packages.Contracts.Models;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

public class Session
{
    public Session(Guid sessionId, SessionGameState gameState, Package package, GameSessionRules rules)
    {
        Id = sessionId;
        Package = package;
        Rules = rules;
        GameState = gameState;
        Questions = package
            .Rounds
            .SelectMany(x => x.Themes)
            .SelectMany(x => x.Questions)
            .ToDictionary(x => x.Id, x => x);
        UpdateRemainingQuestions();
    }
    
    public Guid Id { get; }
    public ISessionState State { get; set; } = new SessionNotStartedState();
    public Package Package { get; }
    public GameSessionRules Rules { get; }
    public SessionGameState GameState { get; }
    public Dictionary<Guid, PackageQuestion> Questions { get; }
    public HashSet<Guid> RemainingQuestions { get; private set; } = new();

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

    public void TransitionToNextRound()
    {
        if (GameState.CurrentRound + 1 > Package.Rounds.Count) return;

        GameState.CurrentRound++;
        foreach (var player in GameState.Players)
        {
            player.ClearQuestionStatus();
        }
        GameState.CurrentQuestion = null;
        GameState.AnsweredQuestions.Clear();
        GameState.FinishedThemes.Clear();
        UpdateRemainingQuestions();
    }

    public PackageQuestion? GetSelectedQuestion()
    {
        return Questions.GetValueOrDefault(GameState.CurrentQuestion ?? Guid.Empty);
    }
    
    public void MarkThemeCompletion()
    {
        if (GameState.CurrentRound < 1 || GameState.CurrentRound > Package.Rounds.Count) return;

        foreach (var theme in Package.Rounds[GameState.CurrentRound - 1].Themes)
        {
            if (theme.Questions.All(x => GameState.AnsweredQuestions.Contains(x.Id)))
                GameState.FinishedThemes.Add(theme.Id);
        }
    }

    private void UpdateRemainingQuestions()
    {
        RemainingQuestions.Clear();
        var roundIndex = GameState.CurrentRound - 1;
        if (roundIndex >= 0 && roundIndex < Package.Rounds.Count)
        {
            RemainingQuestions = Package
                .Rounds[roundIndex]
                .Themes
                .SelectMany(x => x.Questions.Select(y => y.Id))
                .Except(GameState.AnsweredQuestions)
                .ToHashSet();
        }
    }
}