using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SubmitAnswerCorrectnessCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<SubmitAnswerCorrectnessCommand>
{
    public async ValueTask<Unit> Handle(SubmitAnswerCorrectnessCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session?.CurrentQuestion == null ||
            session.Showman.Id != userContext.Id ||
            session.PausedAt != null) return Unit.Value;
        
        if (session.IsFinalRound)
        {
            await HandleFinaleQuestion(session, command);
            return Unit.Value;
        }

        session.Players.ForEach(x =>
        {
            x.BetPrice = null;
            x.IsFullSend = false;
            x.MustFullSend = false;
            x.MustMakeABet = false;
            x.PassOnBet = false;
        });

        if (session.UserAnsweringQuestion == null)
        {
            await HandleNoPlayerAnsweringTheQuestion(session);
            return Unit.Value;
        }

        await HandlePlayerAnsweringQuestion(session, command);
        
        return Unit.Value;
    }
    
    
    private async Task HandleFinaleQuestion(GameSession session, SubmitAnswerCorrectnessCommand command)
    {
        if (session.UserAwaitingFinaleDecision == null) return;

        var playerWaitingDecision = session.Players.First(x => x.Id == session.UserAwaitingFinaleDecision.Value);
        var betValue = playerWaitingDecision.FinalRoundBet ?? playerWaitingDecision.CurrentScore;
        playerWaitingDecision.CurrentScore += command.IsCorrect ? betValue : -betValue;
        playerWaitingDecision.DecisionTakenInFinale = true;
        playerWaitingDecision.BetHidden = false;
        session.UserAwaitingFinaleDecision = session.GetNextFinaleUser();
        session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);

        if (session.UserAwaitingFinaleDecision == null)
        {
            session.DisplayingCorrectAnswer = true;
            session.Timer = new GameSessionTimer(10 + (session.CurrentQuestion?.AnswerParts.Select(x => x.Length).Sum() ?? 0));
        }

        session.RequiresSave = true;
        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Timer,
            state.DisplayingCorrectAnswer,
            state.UserAwaitingFinaleDecision,
            state.Players
        });
    }

    private async Task HandleNoPlayerAnsweringTheQuestion(GameSession session)
    {
        session.MarkCurrentQuestionAsComplete();

        session.UserSelectingQuestion = session.LastQuestionSelectedBy;
        session.Timer = new GameSessionTimer(5 + (session.CurrentQuestion?.AnswerParts.Select(x => x.Length).Sum() ?? 0));
        session.DisplayingCorrectAnswer = true;
        session.WrongAnswers.Clear();
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.UserAnsweringQuestion,
            state.UserSelectingQuestion,
            state.Timer,
            state.Round,
            state.DisplayingCorrectAnswer
        });
    }

    private async Task HandlePlayerAnsweringQuestion(GameSession session, SubmitAnswerCorrectnessCommand command)
    {
        if (!command.IsCorrect) session.WrongAnswers.Add(session.UserAnsweringQuestion!.Value);

        var player = session.Players.First(x => x.Id == session.UserAnsweringQuestion!.Value);
        player.CurrentScore += command.IsCorrect ? session.CurrentQuestion!.Price : session.Rules.NoPenaltyForWrongAnswer || session.CurrentQuestion!.IsSponsored ? 0 : -session.CurrentQuestion.Price;

        session.ShowmanDeciding = false;
        session.Timer = session.PreviousTimer;
        session.Timer?.Unpause();
        session.PreviousTimer = null;

        if (command.IsCorrect || session.CurrentQuestion!.IsSecretQuestion || session.CurrentQuestion.IsAuction || session.WrongAnswers.Count == session.Players.Count || session.CurrentQuestion.IsSponsored)
        {
            session.MarkCurrentQuestionAsComplete();
            session.UserSelectingQuestion = command.IsCorrect ? session.UserAnsweringQuestion : session.LastQuestionSelectedBy;
            session.WrongAnswers.Clear();
            session.Timer = new GameSessionTimer(5 + (session.CurrentQuestion?.AnswerParts.Select(x => x.Length).Sum() ?? 0));
            session.DisplayingCorrectAnswer = true;
        }

        session.UserAnsweringQuestion = null;
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Players,
            state.ShowmanDeciding,
            state.Timer,
            state.UserSelectingQuestion,
            state.UserAnsweringQuestion,
            state.Round,
            state.DisplayingCorrectAnswer
        });
    }
}