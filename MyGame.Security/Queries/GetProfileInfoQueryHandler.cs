using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Security.Contracts.Queries;
using MyGame.Security.Contracts.Responses;
using MyGame.Security.Contracts.Services;

namespace MyGame.Security.Queries;

public class GetProfileInfoQueryHandler(IDbContextFactory<MyGameContext> contextFactory, IUserContext userContext) : IQueryHandler<GetProfileInfoQuery, ProfileInfo?>
{
    public async ValueTask<ProfileInfo?> Handle(GetProfileInfoQuery query, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var user = await context
            .Users
            .AsNoTracking()
            .Where(x => x.Id == userContext.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (user == null) return null;

        return new ProfileInfo
        {
            Id = user.Id,
            Username = user.Username,
            NickName = user.NickName,
            Avatar = user.Avatar,
            Language = user.Language,
            NoPenaltyForWrongAnswer = user.NoPenaltyForWrongAnswer,
            TimeToAnswerQuestion = user.TimeToAnswerQuestion,
            TimeToChooseQuestionByPlayers = user.TimeToChooseQuestionByPlayers,
            TimeToGiveSecretQuestionAway = user.TimeToGiveSecretQuestionAway,
            TimeToMakeABet = user.TimeToMakeABet,
            TimeToSelectFinalTheme = user.TimeToSelectFinalTheme,
            TimeToThinkOnFinalQuestion = user.TimeToThinkOnFinalQuestion
        };
    }
}
