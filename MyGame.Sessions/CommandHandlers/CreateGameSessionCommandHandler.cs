using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Database.Entities;
using MyGame.Packages.Contracts.Models;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using System.Text.Json;
using MyGame.Packages.Contracts.Queries;

namespace MyGame.Sessions.CommandHandlers;

public class CreateGameSessionCommandHandler(
    MyGameContext myGameContext,
    IMediator mediator) : ICommandHandler<CreateGameSessionCommand, Guid>
{
    public async ValueTask<Guid> Handle(CreateGameSessionCommand command, CancellationToken cancellationToken)
    {
        var package = await mediator.Send(new GetPackageQuery(command.PackageId), cancellationToken);
        var showman = await myGameContext.Users.AsNoTracking().Where(x => x.Id == command.ShowmanId).FirstOrDefaultAsync(cancellationToken);

        if (showman == null || package == null) throw new Exception("Prerequisite details not found");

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
                Username = showman.Username,
                IsDisconnected = false,
                IsReady = false
            },
            Rounds = package.Rounds.Select(Create).ToList(),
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
            CreatedAt = session.CreatedOn,
            MaximumNumberOfPlayers = command.MaximumNumberOfPlayers,
            CurrentRound = 1,
            TotalRounds = package.Rounds.Count,
            ShowmanId = command.ShowmanId,
            PackageId = command.PackageId,
            GameState = new SessionGameStateEntity
            {
                SessionId = session.Id,
                Json = JsonSerializer.Serialize(session)
            }
        };

        await myGameContext.Sessions.AddAsync(sessionEntity, cancellationToken);
        await myGameContext.SaveChangesAsync(cancellationToken);

        return session.Id;
    }

    private GameSessionRound Create(PackageRound round, int index)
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
                Questions = theme.Questions.Select(ToQuestion).ToList()
            }).ToList()
        };
    }

    private static GameSessionQuestion ToQuestion(PackageQuestion question)
    {
        var result = new GameSessionQuestion
        {
            Id = Guid.NewGuid(),
            Answer = question.RightAnswer,
            Price = question.DisplayPrice,
            DisplayPrice = question.DisplayPrice,
            IsAuction = question.QuestionType is QuestionType.WithStake,
            IsSponsored = question.QuestionType is QuestionType.NoRisk,
            IsSecretQuestion = question.QuestionType is QuestionType.WithSecret or QuestionType.WithSecretAndCostAnnouncedBeforeGiving or QuestionType.WithSecretWithoutQuestion,
            SecretQuestionTheme = question.Theme,
            IsComplete = false,
            Comments = question.Comments,
            AnswerParts = question.AnswerItems.Select(x => new GameSessionMediaPart
            {
                Content = x.Value,
                Length = x.Duration,
                MediaType = x.MediaType
            }).ToList(),
            QuestionParts = question.QuestionItems.Select(x => new GameSessionMediaPart
            {
                Content = x.Value,
                Length = x.Duration,
                MediaType = x.MediaType
            }).ToList()
        };

        return result;
    }
}
