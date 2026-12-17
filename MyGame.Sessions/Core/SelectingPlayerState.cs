using System.Security.Cryptography;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:selecting-player:v1")]
public class SelectingPlayerState : CommonSessionState
{
    public SelectingPlayerState()
    {
        
    }

    public SelectingPlayerState(Session session)
    {
        session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToGiveSecretQuestionAway));
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        if (command is not SelectPlayerCommand selectPlayerCommand) return;

        var state = session.GameState;
        if (state.Action.Kind != SessionActionKind.SelectPlayer ||
            state.Action.Actor != userContext.Id) return;

        SelectPlayer(session, selectPlayerCommand.PlayerId, userContext.Id);
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;
        
        var selectable = session.GameState.Players
            .Where(x => !x.IsDisconnected && x.Id != session.GameState.Action.Actor)
            .ToList();
        if (selectable.Count == 0) return;

        SelectPlayer(session, selectable[RandomNumberGenerator.GetInt32(0, selectable.Count)].Id);
    }

    private static void SelectPlayer(Session session, Guid playerId, Guid? selectedBy = null)
    {
        var state = session.GameState;
        if (state.Players.All(x => x.Id != playerId)) return;

        state.Action = new SessionAction
        {
            Kind = SessionActionKind.SelectQuestion,
            Actor = playerId
        };
        session.AddEvent(new PlayerSelected { PlayerId = playerId, SelectedBy = selectedBy });
        session.State = new SelectingQuestionState(session);
    }
}
