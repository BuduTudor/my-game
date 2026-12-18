using System.Globalization;
using System.Xml;
using System.Xml.Serialization;
using Mediator;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using MyGame.Infrastructure.Configuration;
using MyGame.Packages.Contracts.Commands;
using MyGame.Packages.Contracts.Messages;
using MyGame.Packages.Contracts.Models;
using MyGame.Packages.Contracts.Queries;
using MyGame.Packages.Hubs;

namespace MyGame.Packages.Xml.Version5;

internal class Version5PackageParser(
    IHubContext<PackageUploadHub> packageUploadHub,
    IOptions<StorageOptions> storageOptions,
    IMediator mediator) : IPackageParser
{
    private Guid _uploaderId;

    public async Task<Package?> ParseAsync(Guid packageId, string contentFilePath, Guid uploaderId = default)
    {
        _uploaderId = uploaderId;

        var serializer = new XmlSerializer(typeof(XmlPackage));
        await using var stream = new FileStream(contentFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var xmlReader = new XmlTextReader(stream);
        xmlReader.Namespaces = false;
        xmlReader.DtdProcessing = DtdProcessing.Prohibit;
        xmlReader.XmlResolver = null;
        
        XmlPackage? xmlPackage;
        try
        {
            xmlPackage = serializer.Deserialize(xmlReader) as XmlPackage;
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            return null;
        }

        if (xmlPackage == null)
            return null;

        var package = new Package { Id = packageId };
        foreach (var round in xmlPackage.Rounds.Round)
        {
            var packageRound = await CreateRound(package.Id, round);
            package.Rounds.Add(packageRound);
        }
        
        return package;
    }

    private async Task<PackageRound> CreateRound(Guid packageId, XmlRound xmlRound)
    {
        await SendUploadProgress(packageId, "Portal.ProcessingRound", new { name = xmlRound.Name });
        
        var round = new PackageRound
        {
            Name = xmlRound.Name,
            IsFinal = string.Equals(xmlRound.Type, "final", StringComparison.InvariantCultureIgnoreCase)
        };

        foreach (var xmlTheme in xmlRound.Themes.Theme)
        {
            var theme = await CreateTheme(packageId, xmlTheme);
            round.Themes.Add(theme);
            if (!round.IsFinal) continue;
            
            foreach (var question in theme.Questions)
            {
                question.QuestionType = QuestionType.WithStakeForAll;
            }
        }
        
        return round;
    }

    private async Task<PackageTheme> CreateTheme(Guid packageId, XmlTheme xmlTheme)
    {
        await SendUploadProgress(packageId, "Portal.ProcessingTheme", new { name = xmlTheme.Name });

        var theme = new PackageTheme
        {
            Name = xmlTheme.Name
        };

        foreach (var xmlQuestion in xmlTheme.Questions.Question)
        {
            if (IsMinigameQuestion(xmlQuestion)) continue;

            var question = await CreateQuestion(packageId, xmlQuestion);
            theme.Questions.Add(question);
        }

        return theme;
    }

    private static bool IsMinigameQuestion(XmlQuestion question)
    {
        var answerType = question.Params.Params.FirstOrDefault(x => x.Name == "answerType")?.Text;
        if (string.Equals(answerType, "client", StringComparison.InvariantCultureIgnoreCase)) return true;

        var questionParam = question.Params.Params.FirstOrDefault(x => x.Name == "question");
        return questionParam?.Item.Any(x => string.Equals(x.Type, "html", StringComparison.InvariantCultureIgnoreCase)) ?? false;
    }
    
    private async Task<PackageQuestion> CreateQuestion(Guid packageId, XmlQuestion xmlQuestion)
    {
        var question = new PackageQuestion
        {
            QuestionType = GetQuestionType(xmlQuestion),
            AnswerType = GetAnswerType(xmlQuestion),
            AnswerDeviation = GetAnswerDeviation(xmlQuestion),
            SelectionMode = GetSelectionMode(xmlQuestion),
            AnswerOptions = GetAnswerOptions(xmlQuestion),
            DisplayPrice = xmlQuestion.Price,
            PriceNumberSet = GetNumberSet(xmlQuestion),
            Theme = xmlQuestion.Params.Params.FirstOrDefault(x => x.Name == "theme")?.Text,
            Comments = null,
            AnswerItems = await LoadQuestionItems(packageId, xmlQuestion, "answer"),
            QuestionItems = await LoadQuestionItems(packageId, xmlQuestion, "question")
        };

        question.RightAnswerSource = GetRightAnswerSource(xmlQuestion, question);
        question.RightAnswer = GetRightAnswer(xmlQuestion, question);

        return question;
    }
    
    private async Task SendUploadProgress(Guid packageId, string message, object parameters)
    {
        await packageUploadHub.Clients.User(_uploaderId.ToString()).SendAsync("ProgressUpdate", new UploadProgressMessage
        {
            PackageId = packageId,
            Message = message,
            Parameters = parameters
        });
    }

    private static QuestionType GetQuestionType(XmlQuestion question)
    {
        return question.Type switch
        {
            "secret" => QuestionType.WithSecret,
            "secretPublicPrice" => QuestionType.WithSecretAndCostAnnouncedBeforeGiving,
            "secretNoQuestion" => QuestionType.WithSecretWithoutQuestion,
            "stake" => QuestionType.WithStake,
            "noRisk" => QuestionType.NoRisk,
            "forAll" => QuestionType.ForAll,
            "stakeAll" => QuestionType.WithStakeForAll,
            _ => QuestionType.Standard
        };
    }
    
    private static AnswerType GetAnswerType(XmlQuestion question)
    {
        var answerTypeParam = question.Params.Params.FirstOrDefault(x => x.Name == "answerType");
        return answerTypeParam?.Text switch
        {
            "select" => AnswerType.Selection,
            "number" => AnswerType.Number,
            "point" => AnswerType.Point,
            _ => AnswerType.Text
        };
    }

    private static double? GetAnswerDeviation(XmlQuestion question)
    {
        var deviationParam = question.Params.Params.FirstOrDefault(x => x.Name == "answerDeviation");
        return deviationParam != null && double.TryParse(deviationParam.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result)
            ? result
            : null;
    }

    private static QuestionSelectionMode GetSelectionMode(XmlQuestion question)
    {
        var selectionTypeParam = question.Params.Params.FirstOrDefault(x => x.Name == "selectionMode");
        return selectionTypeParam?.Text switch
        {
            "any" => QuestionSelectionMode.Any,
            _ => QuestionSelectionMode.ExceptCurrent
        };
    }

    private static MediaType GetMediaType(XmlItem question)
    {
        return question.Type switch
        {
            "image" => MediaType.Image,
            "video" => MediaType.Video,
            "audio" => MediaType.Audio,
            "html" => MediaType.Html,
            _ => MediaType.Text
        };
    }

    private static QuestionPriceNumberSet? GetNumberSet(XmlQuestion question)
    {
        var param = question.Params.Params.FirstOrDefault(x => x is { Name: "price", Type: "numberSet" });
        if (param?.NumberSet == null) return null;

        return new QuestionPriceNumberSet
        {
            Minimum = param.NumberSet.Minimum,
            Maximum = param.NumberSet.Maximum,
            Step = param.NumberSet.Step
        };
    }

    private static List<AnswerOption> GetAnswerOptions(XmlQuestion question)
    {
        var param = question.Params.Params.FirstOrDefault(x => x.Name == "answerOptions");
        if (param == null) return [];
        
        var result = new List<AnswerOption>();
        foreach (var option in param.Params.Where(option => option.Item.Count != 0))
        {
            result.Add(new AnswerOption
            {
                Name = option.Name ?? ('A' + result.Count).ToString(),
                Value = option.Item[0].Text
            });
        }

        return result;
    }

    private async Task<List<QuestionItem>> LoadQuestionItems(Guid packageId, XmlQuestion xmlQuestion, string parameterName)
    {
        var param = xmlQuestion.Params.Params.FirstOrDefault(x => x.Name == parameterName);
        if (param == null) return [];

        var result = new List<QuestionItem>();
        foreach (var item in param.Item)
        {
            if (string.IsNullOrEmpty(item.Text)) continue;
            
            var mediaType = GetMediaType(item);
            
            var (content, duration) = await LoadContent(item, mediaType, packageId);
            result.Add(new QuestionItem
            {
                Value = content,
                Duration = duration,
                MediaType = mediaType
            });
        }
        return result;
    }
    
    private async Task<(string?, int)> LoadContent(XmlItem item, MediaType mediaType, Guid packageId)
    {
        var folder = ToFolder(mediaType);

        if (mediaType is MediaType.Text or MediaType.OralText)
        {
            return (item.Text, (int)Math.Ceiling((double)(item.Text ?? "").Length / 20) + 2);
        }

        var assetPath = $"package/assets/{packageId}/{folder}/{item.Text?.Trim()}";
        var baseDir = Path.GetFullPath(Path.Combine(storageOptions.Value.Path, "Packages", packageId.ToString(), folder));
        var fileName = item.Text?.Trim() ?? string.Empty;
        var filePath = Path.GetFullPath(Path.Combine(baseDir, fileName));
        if (!filePath.StartsWith(baseDir + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException("Invalid media path.");

        var duration = mediaType switch
        {
            MediaType.Image => 3,
            MediaType.Audio or MediaType.Video => await GetMediaDuration(packageId, mediaType, filePath, 20),
            _ => 5
        };
        
        if (mediaType == MediaType.Html)
        {
            await mediator.Send(new SanitizeHtmlContentCommand(filePath));
        }
        
        return (assetPath, duration);
    }

    private async Task<int> GetMediaDuration(Guid packageId, MediaType mediaType, string mediaPath, int defaultDuration)
    {
        await SendUploadProgress(packageId, "Portal.DurationLookup", new { mediaType = mediaType.ToString() });

        return await mediator.Send(new GetFileDurationQuery(mediaPath)) ?? defaultDuration;
    }

    private static RightAnswerSource GetRightAnswerSource(XmlQuestion xmlQuestion, PackageQuestion question)
    {
        if (question.AnswerOptions.Count > 0) return RightAnswerSource.AnswerOptions;

        var answer = xmlQuestion.Right.Answer.FirstOrDefault();
        return !string.IsNullOrEmpty(answer?.Text) ? RightAnswerSource.RightAnswerValue : RightAnswerSource.AnswerItems;
    }

    private static string? GetRightAnswer(XmlQuestion xmlQuestion, PackageQuestion question)
    {
        if (question.RightAnswerSource is RightAnswerSource.AnswerOptions or RightAnswerSource.RightAnswerValue)
            return xmlQuestion.Right.Answer.FirstOrDefault()?.Text;
        
        return question.AnswerItems.FirstOrDefault(x => x.MediaType == MediaType.Text)?.Value;
    }
    
    private static string ToFolder(MediaType mediaType)
    {
        return mediaType switch
        {
            MediaType.Image => "Images",
            MediaType.Video => "Video",
            MediaType.Audio => "Audio",
            MediaType.Html => "Html",
            _ => string.Empty
        };
    }
}