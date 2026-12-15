using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Extensions;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:betting-for-all-question:v1")]
public class BettingForAllState : CommonSessionState
{
    public BettingForAllState()
    {
    }

    public BettingForAllState(Session session)
    {
        var state = session.GameState;
        state.Action = new SessionAction
        {
            Kind = SessionActionKind.Bet
        };
        state.PlayAreaState = SessionPlayAreaState.Betting;
        state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToMakeABet));
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        if (command is not SubmitBetCommand betCommand) return;

        var state = session.GameState;
        if (state.RunningState != SessionRunningState.Running ||
            state.Action is not { Kind: SessionActionKind.Bet, Actor: null } ||
            betCommand.IsPass) return;

        var player = state.Players.FirstOrDefault(x => x.Id == userContext.Id);
        if (player is not { BetAmount: null }) return;

        var minimum = state.QuestionPrice ?? session.GetSelectedQuestion()?.DisplayPrice ?? 0;
        if (betCommand.Amount < minimum || (betCommand.Amount > player.Score && minimum != betCommand.Amount)) return;

        player.BetAmount = betCommand.Amount;
        session.AddEvent(new PlayerBet
        {
            QuestionId = state.CurrentQuestion ?? Guid.Empty,
            PlayerId = player.Id,
            Amount = betCommand.Amount,
            IsFullSend = betCommand.IsFullSend
        });

        if (state.Players.All(x => x.BetAmount != null || x.IsDisconnected))
            EndBetting(session);
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;

        EndBetting(session);
    }

    private static void EndBetting(Session session)
    {
        var state = session.GameState;
        var question = session.GetSelectedQuestion()!;
        var minimum = state.QuestionPrice ?? question.DisplayPrice;
        foreach (var player in state.Players)
        {
            player.BetAmount ??= minimum;
        }

        state.Action = new SessionAction
        {
            Kind = question.GetActionKind(),
            Actor = null,
            Target = state.Action.Target
        };
        session.State = new DisplayingSelectedQuestionState(session, keepBets: true);
        session.AddEvent(new DisplayingSelectedQuestion
        {
            QuestionId = state.CurrentQuestion ?? Guid.Empty
        });
    }
}
