using Microsoft.Extensions.Options;
using MyGame.Sessions.Contracts.Configuration;
using MyGame.Sessions.Contracts.Models;
using System.Collections.Concurrent;

namespace MyGame.Sessions.Services;

internal class GameSessionStorage : IGameSessionStorage
{
    private readonly Dictionary<int, ConcurrentDictionary<Guid, GameSession>> _workerBags = [];
    private readonly ConcurrentDictionary<Guid, GameSession> _gameSessions = [];

    public GameSessionStorage(IOptions<SessionOptions> sessionOptions)
    {
        for (var i = 0; i < sessionOptions.Value.SessionHandlersCount; ++i)
        {
            _workerBags.Add(i, []);
        }
    }

    public void Add(GameSession session)
    {
        if (_gameSessions.ContainsKey(session.Id)) return;

        var minimumSessionsIndex = 0;
        for (var i = 1; i < _workerBags.Count; ++i)
        {
            if (_workerBags[i].Count < _workerBags[minimumSessionsIndex].Count)
            {
                minimumSessionsIndex = i;
            }
        }

        _workerBags[minimumSessionsIndex].TryAdd(session.Id, session);
        _gameSessions.TryAdd(session.Id, session);
    }

    public void Delete(Guid sessionId)
    {
        _gameSessions.TryRemove(sessionId, out var _);

        foreach (var bag in _workerBags.Values)
        {
            bag.TryRemove(sessionId, out var _);
        }
    }

    public IEnumerable<GameSession> GetWorkerSessions(int workerId)
    {
        if (workerId < 0 || workerId >= _workerBags.Count)
            throw new ArgumentException("Worker Id is out of bounds");

        return _workerBags[workerId].Values;
    }

    public GameSession? Get(Guid sessionId)
    {
        return _gameSessions.GetValueOrDefault(sessionId);
    }
}
