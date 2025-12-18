using MyGame.Packages.Contracts.Models;

namespace MyGame.Sessions.Core;

public class Session
{
    public ISessionState State { get; set; } = new SessionNotStartedState();
    public required Package Package { get; set; }
    
}