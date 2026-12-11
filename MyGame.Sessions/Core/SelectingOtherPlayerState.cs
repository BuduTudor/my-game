using Mediator;
using MyGame.Security.Contracts.Services;

namespace MyGame.Sessions.Core;

[SessionState("session:state:selecting-other-player:v1")]
public class SelectingOtherPlayerState : CommonSessionState
{
    public override void HandleTick(Session session)
    {
    }
}