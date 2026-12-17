using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Extensions;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:betting-question:v1")]
public class BettingQuestionState : CommonSessionState
{
    private const int MinimumBetIncrement = 100;

    public BettingQuestionState()
    {
    }

    public BettingQuestionState(Session session)
    {
        var state = session.GameState;
        state.PlayAreaState = SessionPlayAreaState.Betting;
        state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToMakeABet));

        foreach (var p in state.Players)
        {
            p.PassedBet = false;
            p.BetAmount = null;
            p.FullSend = false;
        }

        // The picker is the first actor. With no leader yet, their bet is forced to the starting price,
        // but they still have to confirm it in the UI.
        state.Action.Kind = SessionActionKind.Bet;
        state.Action.Target = null;
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        if (command is not SubmitBetCommand betCommand) return;

        var state = session.GameState;
        if (state.RunningState != SessionRunningState.Running ||
            state.Action is not { Kind: SessionActionKind.Bet, Actor: { } actorId } ||
            actorId != userContext.Id) return;

        var player = state.Players.FirstOrDefault(x => x.Id == actorId);
        if (player == null || player.PassedBet) return;

        var leader = GetLeader(state);
        if (leader?.Id == player.Id) return;

        if (betCommand.IsPass)
        {
            // No leader yet means this is the picker, who must bet.
            if (leader == null) return;

            Pass(session, player);
            return;
        }

        var betAmount = ResolveBetAmount(
            leader, player, betCommand.Amount, betCommand.IsFullSend, GetStartingPrice(session));
        if (betAmount == null) return;

        PlaceBet(session, player, betAmount.Value, betCommand.IsFullSend);
    }

    public override void HandleTick(Session session)
    {
        var state = session.GameState;
        if (state.Action.Kind != SessionActionKind.Bet) return;

        // Nobody is left to be asked.
        if (state.Action.Actor is not { } actorId)
        {
            EndBetting(session);
            return;
        }

        var player = state.Players.FirstOrDefault(x => x.Id == actorId);
        if (player == null)
        {
            EndBetting(session);
            return;
        }

        if (!player.IsDisconnected && !state.Timer.IsExpired()) return;

        // The picker didn't confirm in time: the starting bet is forced anyway.
        if (GetLeader(state) == null && !player.IsDisconnected)
        {
            PlaceBet(session, player, GetStartingPrice(session), false);
            return;
        }

        // Timeout or disconnect counts as a pass.
        Pass(session, player);
    }

    private static int GetStartingPrice(Session session) =>
        session.GameState.QuestionPrice ?? session.GetSelectedQuestion()?.DisplayPrice ?? 0;

    private static void PlaceBet(Session session, SessionPlayer player, int amount, bool isFullSend)
    {
        var state = session.GameState;

        player.BetAmount = amount;
        player.FullSend = isFullSend;
        state.Action.Target = player.Id;

        session.AddEvent(new PlayerBet
        {
            QuestionId = state.CurrentQuestion ?? Guid.Empty,
            PlayerId = player.Id,
            Amount = amount,
            IsFullSend = isFullSend
        });

        Advance(session);
    }

    private static SessionPlayer? GetLeader(SessionGameState state) =>
        state.Players.FirstOrDefault(x => x.Id == state.Action.Target);

    private static int? ResolveBetAmount(
        SessionPlayer? leader, SessionPlayer player, int amount, bool isFullSend, int startingPrice)
    {
        // The picker (no leader yet): from the starting price up to their score.
        // If their score is below the starting price, the starting price is the only valid bet.
        if (leader == null)
        {
            if (isFullSend)
                return player.Score >= startingPrice ? player.Score : null;

            return amount >= startingPrice && amount <= Math.Max(startingPrice, player.Score)
                ? amount
                : null;
        }

        var currentBet = leader.BetAmount ?? 0;

        // A full send has to be strictly higher than the current bet, otherwise it doesn't outbid anything.
        if (isFullSend)
            return player.Score > currentBet ? player.Score : null;

        // Only a full send can beat a full send.
        if (leader.FullSend) return null;

        var minimum = currentBet + MinimumBetIncrement;
        return amount >= minimum && amount <= player.Score ? amount : null;
    }

    private static bool CanOutbid(SessionPlayer candidate, SessionPlayer leader) =>
        candidate.Score > (leader.BetAmount ?? 0);

    private static void Pass(Session session, SessionPlayer player)
    {
        RemoveFromCircle(session, player);
        Advance(session);
    }

    private static void RemoveFromCircle(Session session, SessionPlayer player)
    {
        if (player.PassedBet) return;

        player.PassedBet = true;
        player.BetAmount = null;
        player.FullSend = false;
        session.AddEvent(new PlayerPassedBet
        {
            QuestionId = session.GameState.CurrentQuestion ?? Guid.Empty,
            PlayerId = player.Id
        });
    }

    private static void Advance(Session session)
    {
        if (!MoveToNext(session))
            EndBetting(session);
    }

    private static bool MoveToNext(Session session)
    {
        var state = session.GameState;
        var players = state.Players.ToList();
        var leader = GetLeader(state);
        if (leader == null || players.Count == 0) return false;

        var currentIndex = players.FindIndex(x => x.Id == state.Action.Actor);
        if (currentIndex < 0) currentIndex = players.FindIndex(x => x.Id == leader.Id);

        for (var offset = 1; offset <= players.Count; ++offset)
        {
            var candidate = players[(currentIndex + offset) % players.Count];

            if (candidate.PassedBet) continue;

            if (candidate.Id == leader.Id) return false;

            if (candidate.IsDisconnected || !CanOutbid(candidate, leader))
            {
                RemoveFromCircle(session, candidate);
                continue;
            }

            state.Action.Actor = candidate.Id;
            state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToMakeABet));
            return true;
        }

        return false;
    }

    private static void EndBetting(Session session)
    {
        var state = session.GameState;
        var question = session.GetSelectedQuestion();
        var minimumPrice = state.QuestionPrice ?? question?.DisplayPrice ?? 0;

        var winner = GetLeader(state);
        if (winner == null)
        {
            if (state.CurrentQuestion is { } questionId)
            {
                state.AnsweredQuestions.Add(questionId);
                session.RemainingQuestions.Remove(questionId);
            }
            state.Action.Kind = SessionActionKind.None;
            state.Action.Actor = null;
            session.State = new DisplayingQuestionAnswerState(session);
            session.AddEvent(new QuestionSkipped { QuestionId = state.CurrentQuestion ?? Guid.Empty });
            return;
        }

        state.QuestionPrice = winner.BetAmount ?? minimumPrice;
        state.Action = new SessionAction
        {
            Kind = question?.GetActionKind() ?? SessionActionKind.Answer,
            Actor = winner.Id,
            Target = winner.Id
        };
        session.State = new DisplayingSelectedQuestionState(session);
        session.AddEvent(new DisplayingSelectedQuestion
        {
            QuestionId = state.CurrentQuestion ?? Guid.Empty
        });
    }
}
