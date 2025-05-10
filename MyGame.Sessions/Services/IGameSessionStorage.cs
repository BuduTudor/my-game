using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Services;

public interface IGameSessionStorage
{
    void Add(GameSession session);
    void Delete(Guid sessionId);
    IEnumerable<GameSession> GetWorkerSessions(int workerId);
    GameSession? Get(Guid sessionId);
}
