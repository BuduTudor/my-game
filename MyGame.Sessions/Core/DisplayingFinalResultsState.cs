using Mediator;
using MyGame.Security.Contracts.Services;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-final-results:v1")]
public class DisplayingFinalResultsState : CommonSessionState
{
    public override void HandleTick(Session session)
    {
    }
}