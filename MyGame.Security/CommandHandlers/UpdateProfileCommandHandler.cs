using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Infrastructure.Extensions;
using MyGame.Infrastructure.Services;
using MyGame.Security.Contracts.Commands;
using MyGame.Security.Contracts.Services;

namespace MyGame.Security.CommandHandlers;

public class UpdateProfileCommandHandler(IDbContextFactory<MyGameContext> contextFactory, IUserContext userContext, IStorageService storageService) : ICommandHandler<UpdateProfileCommand>
{
    public async ValueTask<Unit> Handle(UpdateProfileCommand command, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var user = await context
            .Users
            .Where(x => x.Id == userContext.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (user == null) return Unit.Value;

        user.NickName = command.NickName;
        user.Language = command.Language;
        user.TimeToAnswerQuestion = command.TimeToAnswerQuestion;
        user.TimeToChooseQuestionByPlayers = command.TimeToChooseQuestionByPlayers;
        user.TimeToGiveSecretQuestionAway = command.TimeToGiveSecretQuestionAway;
        user.TimeToMakeABet = command.TimeToMakeABet;
        user.TimeToSelectFinalTheme = command.TimeToSelectFinalTheme;
        user.TimeToThinkOnFinalQuestion = command.TimeToThinkOnFinalQuestion;

        if (command.Avatar != null && command.Avatar.Contains(','))
        {
            var avatar = command.Avatar?.Split(',')[1]?.DeserializeBase64();

            if (avatar != null)
            {
                using var stream = new MemoryStream(avatar);
                var fileName = $"{Guid.NewGuid()}.jpg";
                await storageService.SaveFileAsync("Avatars", fileName, stream);
                if (user.Avatar != null)
                {
                    var existingPath = storageService.GetFullPath(user.Avatar);
                    storageService.DeleteFile(existingPath);
                }
                
                user.Avatar = $"avatars/{fileName}";
            }
        }

        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
