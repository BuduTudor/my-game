using Mediator;
using MyGame.Security.Contracts.Services;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-no-risk-message:v1")]
public class DisplayingNoRiskMessageState : CommonSessionState
{
    public override void HandleTick(Session session)
    {
    }
}