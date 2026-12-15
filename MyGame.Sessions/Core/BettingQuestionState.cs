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
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        if (command is not SubmitBetCommand betCommand) return;

        var state = session.GameState;
        if (state.RunningState != SessionRunningState.Running ||
            state.Action is not { Kind: SessionActionKind.Bet, Actor: { } actorId } ||
            actorId != userContext.Id) return;

        var player = state.Players.FirstOrDefault(x => x.Id == actorId);
        if (player == null) return;

        if (betCommand.IsPass)
        {
            if (state.Action.Target == null) return;

            Pass(session, player);
            return;
        }

        var betAmount = ResolveBetAmount(state, player, betCommand.Amount, betCommand.IsFullSend);
        if (betAmount == null) return;

        player.BetAmount = betAmount;
        player.FullSend = betCommand.IsFullSend;
        player.PassedBet = true;
        state.Action.Target = player.Id;

        session.AddEvent(new PlayerBet
        {
            QuestionId = state.CurrentQuestion ?? Guid.Empty,
            PlayerId = player.Id,
            Amount = betAmount.Value,
            IsFullSend = betCommand.IsFullSend
        });

        Advance(session);
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;

        var state = session.GameState;
        if (state.Action is not { Kind: SessionActionKind.Bet, Actor: { } actorId }) return;

        var player = state.Players.FirstOrDefault(x => x.Id == actorId);
        if (player == null) return;
        
        if (state.Action.Target == null && !player.IsDisconnected)
        {
            var minimum = state.QuestionPrice ?? session.GetSelectedQuestion()?.DisplayPrice ?? 0;
            player.BetAmount = minimum;
            player.FullSend = false;
            player.PassedBet = true;
            state.Action.Target = player.Id;
            session.AddEvent(new PlayerBet
            {
                QuestionId = state.CurrentQuestion ?? Guid.Empty,
                PlayerId = player.Id,
                Amount = minimum,
                IsFullSend = false
            });
            Advance(session);
            return;
        }

        Pass(session, player);
    }

    private static int? ResolveBetAmount(SessionGameState state, SessionPlayer player, int amount, bool isFullSend)
    {
        var leader = state.Players.FirstOrDefault(x => x.Id == state.Action.Target);
        var questionPrice = state.QuestionPrice ?? 0;

        if (isFullSend)
        {
            var fullSendAmount = player.Score;
            if (fullSendAmount <= 0) return null;

            if (leader == null)
                return fullSendAmount >= questionPrice ? fullSendAmount : null;

            if (leader.FullSend)
                return fullSendAmount;

            return fullSendAmount > (leader.BetAmount ?? 0) ? fullSendAmount : null;
        }

        if (leader == null)
            return amount >= questionPrice && amount <= Math.Max(questionPrice, player.Score)
                ? amount
                : null;

        if (leader.FullSend) return null;

        var minimum = (leader.BetAmount ?? 0) + MinimumBetIncrement;
        return amount >= minimum && amount <= player.Score ? amount : null;
    }

    private static void Pass(Session session, SessionPlayer player)
    {
        MarkPassed(session, player);
        Advance(session);
    }

    private static void MarkPassed(Session session, SessionPlayer player)
    {
        if (player is { PassedBet: false, BetAmount: null }) return;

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
        var state = session.GameState;
        var players = state.Players.ToList();
        if (players.Count == 0)
        {
            EndBetting(session);
            return;
        }

        var currentIndex = players.FindIndex(x => x.Id == state.Action.Actor);
        for (var offset = 1; offset <= players.Count; ++offset)
        {
            var candidate = players[(currentIndex + offset) % players.Count];

            if (candidate is { PassedBet: true, BetAmount: null }) continue;

            if (candidate.Id == state.Action.Target) continue;

            if (candidate.IsDisconnected)
            {
                candidate.PassedBet = true;
                continue;
            }

            if (state.Action.Target is { } targetId)
            {
                var leader = players.First(x => x.Id == targetId);
                var minimum = leader.FullSend
                    ? (candidate.Score > 0 ? candidate.Score : (int?)null)
                    : (leader.BetAmount ?? 0) + MinimumBetIncrement;

                if (minimum == null || candidate.Score < minimum)
                {
                    MarkPassed(session, candidate);
                    continue;
                }
            }

            state.Action.Actor = candidate.Id;
            state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToMakeABet));
            return;
        }

        EndBetting(session);
    }

    private static void EndBetting(Session session)
    {
        var state = session.GameState;
        var question = session.GetSelectedQuestion();
        var minimumPrice = state.QuestionPrice ?? question?.DisplayPrice ?? 0;
        var players = state.Players.ToList();

        var leader = players.FirstOrDefault(x => x.Id == state.Action.Target);
        SessionPlayer? winner = null;
        if (leader is { IsDisconnected: false })
        {
            winner = leader;
        }
        else if (leader != null)
        {
            winner = players
                .Where(x => x is { BetAmount: not null, IsDisconnected: false })
                .OrderByDescending(x => x.BetAmount ?? 0)
                .FirstOrDefault();
        }

        winner ??= players.FirstOrDefault(x => x.Id == state.Action.Actor);
        winner ??= players.FirstOrDefault(x => !x.IsDisconnected) ?? players.FirstOrDefault();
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
