using MyGame.Sessions.Core;

namespace MyGame.Sessions.Services;

public interface IGameSessionStorage
{
    Session Add(Session session);
    void Delete(Guid sessionId);
    IEnumerable<Session> GetWorkerSessions(int workerId);
    Session? Get(Guid sessionId);
}
