using System.Xml;
using System.Xml.Serialization;
using Mediator;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using MyGame.Infrastructure.Configuration;
using MyGame.Packages.Contracts.Messages;
using MyGame.Packages.Contracts.Models;
using MyGame.Packages.Contracts.Queries;
using MyGame.Packages.Extensions;
using MyGame.Packages.Hubs;

namespace MyGame.Packages.Xml.Version4;

internal class Version4PackageParser(
    IOptions<StorageOptions> storageOptions,
    IMediator mediator,
    IHubContext<PackageUploadHub> packageUploadHub) : IPackageParser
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

        foreach (var xmlRound in xmlPackage.Rounds.Round)
        {
            var round = await CreateRound(package.Id, xmlRound);
            package.Rounds.Add(round);
        }

        return package;
    }
    
    private async Task<PackageRound> CreateRound(Guid packageId, XmlPackageRound xmlRound)
    {
        await SendUploadProgress(packageId, "Portal.ProcessingRound", new { name = xmlRound.Name });

        var round = new PackageRound
        {
            Id = Guid.NewGuid(),
            Name = xmlRound.Name,
            IsFinal = string.Equals(xmlRound.Type, "final", StringComparison.InvariantCultureIgnoreCase)
        };

        foreach (var xmlTheme in xmlRound.Themes.Theme)
        {
            var theme = await CreateTheme(packageId, xmlTheme);
            round.Themes.Add(theme);
        }

        return round;
    }

    private async Task<PackageTheme> CreateTheme(Guid packageId, XmlPackageRoundTheme xmlTheme)
    {
        await SendUploadProgress(packageId, "Portal.ProcessingTheme", new { name = xmlTheme.Name });

        var theme = new PackageTheme
        {
            Id = Guid.NewGuid(),
            Name = xmlTheme.Name,
            Comments = xmlTheme.Info.Comments
        };

        foreach (var xmlQuestion in xmlTheme.Questions.Question)
        {
            var question = await CreateQuestion(packageId, xmlQuestion);
            theme.Questions.Add(question);
        }

        return theme;
    }

    private async Task<PackageQuestion> CreateQuestion(Guid packageId, XmlPackageRoundThemeQuestion xmlQuestion)
    {
        var question = new PackageQuestion
        {
            Id = Guid.NewGuid(),
            RightAnswer = string.Join(", ", xmlQuestion.Right.Answer.Select(x => x.Trim())),
            PriceNumberSet = int.TryParse(xmlQuestion.Type.Param.FirstOrDefault(x => x.Name == "cost")?.Value, out var priceOverride)
                ? new QuestionPriceNumberSet { Minimum = priceOverride, Maximum = priceOverride, Step = 0 }
                : null,
            DisplayPrice = xmlQuestion.Price,
            QuestionType = xmlQuestion.Type.Name.ToLower() switch
            {
                "auction" => QuestionType.WithStake,
                "sponsored" => QuestionType.NoRisk,
                "cat" or "bagcat" => QuestionType.WithSecret,
                _ => QuestionType.Standard
            },
            Theme = xmlQuestion.Type.Param.FirstOrDefault(x => x.Name == "theme")?.Value,
            Comments = xmlQuestion.Info.Comments
        };

        await AddQuestionParts(packageId, question, xmlQuestion);

        return question;
    }

    private async Task AddQuestionParts(Guid packageId, PackageQuestion question, XmlPackageRoundThemeQuestion xmlQuestion)
    {
        var hasMarker = false;

        foreach (var atom in xmlQuestion.Scenario.Atom)
        {
            var mediaType = atom.ToMediaType();
            if (mediaType == QuestionMediaType.Marker)
            {
                hasMarker = true;
                continue;
            }

            if (mediaType == QuestionMediaType.Say)
            {
                question.Comments = atom.Text;
                continue;
            }

            var (content, length) = await LoadContent(atom, packageId);
            var item = new QuestionItem
            {
                Value = content,
                Duration = length,
                MediaType = mediaType switch
                {
                    QuestionMediaType.Image => MediaType.Image,
                    QuestionMediaType.Video => MediaType.Video,
                    QuestionMediaType.Audio => MediaType.Audio,
                    _ => MediaType.Text
                }
            };

            if (hasMarker)
            {
                question.AnswerItems.Add(item);
            }
            else
            {
                question.QuestionItems.Add(item);
            }
        }
    }

    private async Task<(string?, int)> LoadContent(XmlPackageRoundThemeQuestionAtom? atom, Guid packageId)
    {
        if (atom == null) return (null, 2);

        var mediaType = atom.ToMediaType();
        var folder = mediaType.ToFolder();

        if (mediaType is QuestionMediaType.Marker or QuestionMediaType.Say)
        {
            return (null, 2);
        }

        if (mediaType == QuestionMediaType.Text)
        {
            return (atom.Text, (int)Math.Ceiling((double)(atom.Text ?? "").Length / 20) + 2);
        }

        var fileName = atom.Text ?? string.Empty;
        var baseDir = Path.GetFullPath(Path.Combine(storageOptions.Value.Path, "Packages", packageId.ToString(), folder));
        var filePath = Path.GetFullPath(Path.Combine(baseDir, fileName));
        if (!filePath.StartsWith(baseDir + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException("Invalid media path.");

        if (mediaType == QuestionMediaType.Image)
        {
            if (!File.Exists(filePath)) return (null, 3);

            return ($"package/assets/{packageId}/{folder}/{fileName}", 3);
        }

        if (!File.Exists(filePath)) return (null, 2);

        await SendUploadProgress(packageId, "Portal.DurationLookup", new { mediaType = mediaType.ToString() });

        var duration = await mediator.Send(new GetFileDurationQuery(filePath)) ?? 20;

        return ($"package/assets/{packageId}/{folder}/{fileName}", duration);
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
}