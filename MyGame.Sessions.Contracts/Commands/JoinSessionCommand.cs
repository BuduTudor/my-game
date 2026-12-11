using Mediator;
using MyGame.Packages.Contracts.Models;
using MyGame.Security.Contracts.Models;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Contracts.Commands;

public class JoinSessionCommand(Guid sessionId) : ICommand<JoinSessionResult>
{
    public Guid SessionId { get; } = sessionId;
    public UserInfo? User { get; set; }
}

public class JoinSessionResult(bool successful, SessionGameState? state = null, bool newPlayer = false)
{
    public bool Successful { get; set; } = successful;
    public SessionGameState? State { get; set; } = state;
    public bool NewPlayer { get; set; } = newPlayer;
    public Package? Package { get; set; }
}
