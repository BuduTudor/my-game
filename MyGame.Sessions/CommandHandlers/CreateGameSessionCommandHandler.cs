using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Database.Entities;
using MyGame.Packages.Contracts.Models;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using System.Text.Json;

namespace MyGame.Sessions.CommandHandlers;

public class CreateGameSessionCommandHandler(MyGameContext myGameContext) : ICommandHandler<CreateGameSessionCommand, Guid>
{
    public async ValueTask<Guid> Handle(CreateGameSessionCommand command, CancellationToken cancellationToken)
    {
        var showman = await myGameContext.Users.AsNoTracking().Where(x => x.Id == command.ShowmanId).FirstOrDefaultAsync(cancellationToken);
        var package = await myGameContext.Packages.AsNoTracking().Where(x => x.Id == command.PackageId).FirstOrDefaultAsync(cancellationToken);

        if (showman == null || package == null) throw new Exception("Prerequisite details not found");

        var packageContent = JsonSerializer.Deserialize<Package>(package.PackageJson ?? string.Empty) ?? throw new Exception("Package not found");
        var session = new GameSession
        {
            Id = Guid.NewGuid(),
            CreatedOn = DateTime.UtcNow,
            LastSavedOn = DateTime.UtcNow,
            MaximumNumberOfPlayers = command.MaximumNumberOfPlayers,
            Name = command.Name,
            Showman = new GameSessionParticipant
            {
                Id = showman.Id,
                Avatar = showman.Avatar,
                CurrentScore = 0,
                NickName = showman.NickName ?? showman.Username,
                IsDisconnected = false,
                IsReady = false
            },
            Rounds = packageContent!.Rounds.Select((x, i) => Create(x, i, package.Id)).ToList(),
            CurrentQuestion = null,
            Rules = new()
            {
                NoPenaltyForWrongAnswer = showman.NoPenaltyForWrongAnswer,
                TimeToAnswerQuestion = showman.TimeToAnswerQuestion,
                TimeToChooseQuestionByPlayers = showman.TimeToChooseQuestionByPlayers,
                TimeToGiveSecretQuestionAway = showman.TimeToGiveSecretQuestionAway,
                TimeToMakeABet = showman.TimeToMakeABet,
                TimeToSelectFinalTheme = showman.TimeToSelectFinalTheme,
                TimeToThinkOnFinalQuestion = showman.TimeToThinkOnFinalQuestion
            }
        };
        var sessionEntity = new SessionEntity
        {
            Id = session.Id,
            Name = session.Name,
            CreatedOn = session.CreatedOn,
            MaximumNumberOfPlayers = command.MaximumNumberOfPlayers,
            CurrentRound = 1,
            TotalRounds = packageContent!.Rounds.Count,
            ShowmanId = command.ShowmanId,
            PackageId = command.PackageId,
            State = new SessionStateEntity
            {
                SessionId = session.Id,
                StateJson = JsonSerializer.Serialize(session)
            }
        };

        await myGameContext.Sessions.AddAsync(sessionEntity, cancellationToken);
        await myGameContext.SaveChangesAsync(cancellationToken);

        return session.Id;
    }

    private GameSessionRound Create(PackageRound round, int index, Guid packageId)
    {
        return new GameSessionRound
        {
            Name = round.Name,
            Index = index + 1,
            IsFinal = round.IsFinal,
            Themes = round.Themes.Select(theme => new GameSessionTheme
            {
                Id = Guid.NewGuid(),
                Name = theme.Name,
                Comments = theme.Comments,
                IsRemoved = false,
                Questions = theme.Questions.Select(question => ToQuestion(question, packageId)).ToList()
            }).ToList()
        };
    }

    private GameSessionQuestion ToQuestion(PackageQuestion question, Guid packageId)
    {
        var result = new GameSessionQuestion
        {
            Id = Guid.NewGuid(),
            Answer = question.Answer,
            Price = question.Price,
            DisplayPrice = question.DisplayPrice,
            IsAuction = question.IsAuction,
            IsSponsored = question.IsSponsored,
            IsSecretQuestion = question.IsSecretQuestion,
            SecretQuestionTheme = question.SecretQuestionTheme,
            IsComplete = false,
            Comments = question.Comments,
            AnswerParts = question.AnswerParts.Select(x => new GameSessionMediaPart
            {
                Content = x.Content,
                Length = x.Duration,
                MediaType = x.MediaType
            }).ToList(),
            QuestionParts = question.QuestionParts.Select(x => new GameSessionMediaPart
            {
                Content = x.Content,
                Length = x.Duration,
                MediaType = x.MediaType
            }).ToList()
        };

        return result;
    }
}
