using MyGame.Sessions.Core;

namespace MyGame.Sessions.Services;

public interface IGameSessionStorage
{
    Session Add(Session session);
    void Delete(Guid sessionId);
    IEnumerable<Session> GetWorkerSessions(int workerId);
    IEnumerable<Session> GetAll();
    Session? Get(Guid sessionId);
}
