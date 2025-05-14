using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SendCurrentQuestionCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender) : ICommandHandler<SendCurrentQuestionCommand>
{
    public async ValueTask<Unit> Handle(SendCurrentQuestionCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session?.CurrentQuestion == null) return Unit.Value;

        session.DisplayingSelectedQuestion = false;

        var userId = session.LastQuestionSelectedBy;
        var (_, question) = session.FindQuestion(session.CurrentQuestion.Id);
        if (question == null) return Unit.Value;
        
        var extraTime = session.CurrentQuestion.QuestionParts.Select(x => x.Length ?? 0).Sum();

        if (question.IsSecretQuestion && session.Players.Any(x => x.Id != userId && !x.IsDisconnected))
        {
            session.Timer = new GameSessionTimer(session.Rules.TimeToGiveSecretQuestionAway);
            session.UserSelectingPlayer = userId;
        }
        else if (question.IsAuction)
        {
            session.Timer = new GameSessionTimer(session.Rules.TimeToMakeABet);
            session.UserMakingABet = userId;
            session.CurrentQuestion.NextBetPrice = session.CurrentQuestion.Price;
            var player = session.Players.First(x => x.Id == userId);
            player.MustMakeABet = true;
        }
        else if (question.IsSponsored)
        {
            session.DisplayingSponsoredMessage = true;
            session.Timer = new GameSessionTimer(3);
            session.UserAnsweringQuestion = userId;
        }
        else
        {
            session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion + extraTime);
        }

        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Timer,
            state.CurrentQuestion,
            state.UserSelectingQuestion,
            state.UserSelectingPlayer,
            state.UserMakingABet,
            state.Players,
            state.BetPrice,
            state.UserAnsweringQuestion,
            state.DisplayingSponsoredMessage
        });
        
        return Unit.Value;
    }
}