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
        if (command is SelectPlayerCommand selectPlayerCommand)
        {
            if (session.GameState.NextActionExecutedBy != userContext.Id) return;

            SelectPlayer(session, selectPlayerCommand.PlayerId, userContext.Id);
        }
    }

    public override void HandleTick(Session session)
    {
        var randomIndex = RandomNumberGenerator.GetInt32(0, session.GameState.CurrentActionSelectablePlayers.Count);
        SelectPlayer(session, session.GameState.CurrentActionSelectablePlayers.ElementAt(randomIndex));
    }

    private static void SelectPlayer(Session session, Guid playerId, Guid? selectedBy = null)
    {
        session.GameState.NextActionExecutedBy = playerId;
        session.GameState.CurrentActionSelectablePlayers.Clear();
        session.GameState.ActionState = SessionActionState.SelectingQuestion;
        session.AddEvent(new PlayerSelected { PlayerId = playerId, SelectedBy = selectedBy });
        session.State = new SelectingQuestionState(session);
    }
}