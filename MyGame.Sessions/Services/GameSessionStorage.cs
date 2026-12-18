using Microsoft.Extensions.Options;
using MyGame.Sessions.Contracts.Configuration;
using System.Collections.Concurrent;
using MyGame.Sessions.Core;

namespace MyGame.Sessions.Services;

internal class GameSessionStorage : IGameSessionStorage
{
    private readonly Dictionary<int, ConcurrentDictionary<Guid, Session>> _workerBags = [];
    private readonly ConcurrentDictionary<Guid, Session> _gameSessions = [];

    public GameSessionStorage(IOptions<SessionOptions> sessionOptions)
    {
        for (var i = 0; i < sessionOptions.Value.SessionHandlersCount; ++i)
        {
            _workerBags.Add(i, []);
        }
    }

    public Session Add(Session session)
    {
        if (!_gameSessions.TryAdd(session.Id, session))
            return _gameSessions[session.Id];

        var minimumSessionsIndex = 0;
        for (var i = 1; i < _workerBags.Count; ++i)
        {
            if (_workerBags[i].Count < _workerBags[minimumSessionsIndex].Count)
            {
                minimumSessionsIndex = i;
            }
        }

        _workerBags[minimumSessionsIndex].TryAdd(session.Id, session);
        return session;
    }

    public void Delete(Guid sessionId)
    {
        if (!_gameSessions.TryRemove(sessionId, out var session)) return;

        session.CancelPendingCommands();

        foreach (var bag in _workerBags.Values)
        {
            bag.TryRemove(sessionId, out var _);
        }
    }

    public IEnumerable<Session> GetWorkerSessions(int workerId)
    {
        if (workerId < 0 || workerId >= _workerBags.Count)
            throw new ArgumentException("Worker Id is out of bounds");

        return _workerBags[workerId].Values;
    }

    public Session? Get(Guid sessionId)
    {
        return _gameSessions.GetValueOrDefault(sessionId);
    }

    public IEnumerable<Session> GetAll() => _gameSessions.Values;
}
