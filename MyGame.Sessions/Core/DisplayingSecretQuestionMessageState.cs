using System.Security.Cryptography;
using MyGame.Packages.Contracts.Models;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-secret-question-message:v1")]
public class DisplayingSecretQuestionMessageState : CommonSessionState
{
    public DisplayingSecretQuestionMessageState()
    {
        
    }

    public DisplayingSecretQuestionMessageState(Session session)
    {
        session.GameState.PlayAreaState = SessionPlayAreaState.DisplayingSecretQuestionMessage;
        session.GameState.Action.Kind = SessionActionKind.SelectPlayer;
        session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToGiveSecretQuestionAway));
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        if (command is SelectPlayerCommand selectPlayerCommand)
        {
            SelectPlayer(session, selectPlayerCommand, userContext);
        }
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;
        
        var players = session.GameState
            .Players
            .Where(x => !x.IsDisconnected && x.Id != session.GameState.Action.Actor)
            .ToArray();
        if (players.Length == 0)
        {
            SelectPlayer(session, session.GameState.Action.Actor!.Value);
        }
        else
        {
            var playerIndex = RandomNumberGenerator.GetInt32(0, players.Length);
            var player = players[playerIndex];
            SelectPlayer(session, player.Id);
        }
    }

    private static void SelectPlayer(Session session, SelectPlayerCommand selectPlayerCommand, IUserContext userContext)
    {
        var state = session.GameState;
        if (state.RunningState != SessionRunningState.Running ||
            state.Action.Actor != userContext.Id) return;

        SelectPlayer(session, selectPlayerCommand.PlayerId);
    }

    private static void SelectPlayer(Session session, Guid playerId)
    {
        session.GameState.Action.Actor = playerId;
        session.GameState.Action.Target = playerId;
        session.GameState.Action.Kind = SessionActionKind.Answer;

        var question = session.GetSelectedQuestion()!;
        if (question.QuestionType == QuestionType.WithSecretWithoutQuestion)
        {
            session.State = new DisplayingNoQuestionMessageState(session);
            session.AddEvent(new DisplayingSelectedQuestion { QuestionId = question.Id });
        }
        else if (question.PriceNumberSet is { Step: > 0 } priceSet &&
                  priceSet.Minimum != priceSet.Maximum)
        {
            session.State = new ChoosingQuestionPriceState(session);
            session.AddEvent(new ChoosingQuestionPrice { QuestionId = question.Id });
        }
        else
        {
            session.State = new DisplayingSelectedQuestionState(session);
            session.AddEvent(new DisplayingSelectedQuestion { QuestionId = question.Id });
        }
    }
}