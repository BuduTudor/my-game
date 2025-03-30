using Microsoft.Extensions.Options;
using MyGame.Api.Models;
using MyGame.Infrastructure.Configuration;
using MyGame.Packages.Models;
using System.Text.RegularExpressions;

namespace MyGame.Api.Services;

public class GameRoundCreator : IGameRoundCreator
{
    private static readonly Regex _durationRegex = new Regex("duration=([0-9|\\.]+)");

    private readonly StorageOptions _storageOptions;
    private readonly ILogger<GameRoundCreator> _logger;

    public GameRoundCreator(ILogger<GameRoundCreator> logger, IOptions<StorageOptions>? storageOptions = null)
    {
        _storageOptions = storageOptions?.Value ?? new StorageOptions();
        _logger = logger;
    }

    public GameSessionRound Create(PackageRound round, int index, Guid packageId)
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
