using Ionic.Zip;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGame.Database;
using MyGame.Database.Entities;
using MyGame.Infrastructure.Configuration;
using MyGame.Packages.Contracts.Messages;
using MyGame.Packages.Extensions;
using MyGame.Packages.Hubs;
using MyGame.Packages.Models;
using MyGame.Packages.Models.Xml;
using Quartz;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace MyGame.Packages.Jobs;

public partial class ImportPackageJob(
    ILogger<ImportPackageJob> logger,
    MyGameContext myGameContext,
    IHubContext<PackageUploadHub> packageUploadHub,
    IOptions<StorageOptions> storageOptions) : IJob
{
    private const string ContentFileName = "content.xml";
    private static readonly Regex _folderRegex = FolderRegex();
    private static readonly Regex _durationRegex = DurationRegex();

    public async Task Execute(IJobExecutionContext context)
    {
        var packageId = context.JobDetail.JobDataMap.GetGuid("packageId");

        var package = await myGameContext.Packages.Where(x => x.Id == packageId).FirstOrDefaultAsync();
        if (package == null) return;

        try
        {
            package.ProcessingStatus = Database.Models.PackageProcessingStatus.InProgress;
            await myGameContext.SaveChangesAsync();

            var serializer = new XmlSerializer(typeof(XmlPackage));
            using var xmlReader = new XmlTextReader(UnzipPackageContents(package))
            {
                Namespaces = false
            };

            if (serializer.Deserialize(xmlReader) is not XmlPackage xmlPackage)
            {
                throw new ArgumentNullException(nameof(xmlPackage));
            }

            package.PackageJson = JsonSerializer.Serialize(await GetPackage(package.Id, package.Name, xmlPackage));

            package.ProcessedOn = DateTime.UtcNow;
            package.ProcessingStatus = Database.Models.PackageProcessingStatus.Completed;
            await myGameContext.SaveChangesAsync();

            await SendUploadProgress(packageId, "Finished", new object());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected exception occurred");
            await SendUploadProgress(packageId, "Portal.UnexpectedProcessingError", new object());
            package.ProcessedOn = DateTime.UtcNow;
            package.ProcessingMessage = ex.Message;
            package.ProcessingStatus = Database.Models.PackageProcessingStatus.Failed;
            await myGameContext.SaveChangesAsync();
        }
    }

    private string UnzipPackageContents(PackageEntity package)
    {
        using var zipFile = ZipFile.Read(package.UploadedPath);
        var files = zipFile.ToList();

        var contentFile = files.FirstOrDefault(x => x.FileName == ContentFileName);
        if (contentFile == null)
        {
            // send message
            throw new Exception("No content file");
        }

        var extractPath = Path.Combine(storageOptions.Value.Path, "Packages", package.Id.ToString());
        package.ProcessedPath = extractPath;
        contentFile.Extract(extractPath);

        var contentXmlPath = Path.Combine(extractPath, ContentFileName);
        var content = new StringBuilder(File.ReadAllText(contentXmlPath));

        foreach (var zip in files)
        {
            try
            {
                var matches = _folderRegex.Match(zip.FileName);
                if (!matches.Success) continue;

                var prefix = matches.Groups[1].Value;
                var fileName = matches.Groups[2].Value;
                var newFileName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";

                content.Replace($"@{Uri.UnescapeDataString(fileName)}", newFileName);
                zip.FileName = $"{prefix}/{newFileName}";
                zip.Extract(extractPath);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Could not process file {fileName}", zip.FileName);
            }
        }

        File.WriteAllText(contentXmlPath, content.ToString());

        return contentXmlPath;
    }

    private async Task<Package> GetPackage(Guid packageId, string packageName, XmlPackage xmlPackage)
    {
        var package = new Package
        {
            Id = packageId,
            Name = packageName,
        };

        foreach (var xmlRound in xmlPackage.Rounds.Round)
        {
            var round = await CreateRound(package.Id, xmlRound).ConfigureAwait(false);
            package.Rounds.Add(round);
        }

        return package;
    }

    private async Task<PackageRound> CreateRound(Guid packageId, XmlPackageRound xmlRound)
    {
        await SendUploadProgress(packageId, "Portal.ProcessingRound", new { name = xmlRound.Name }).ConfigureAwait(false);

        var round = new PackageRound
        {
            Id = Guid.NewGuid(),
            Name = xmlRound.Name,
            IsFinal = string.Equals(xmlRound.Type, "final", StringComparison.InvariantCultureIgnoreCase)
        };

        foreach (var xmlTheme in xmlRound.Themes.Theme)
        {
            var theme = await CreateTheme(packageId, xmlTheme).ConfigureAwait(false);
            round.Themes.Add(theme);
        }

        return round;
    }

    private async Task<PackageTheme> CreateTheme(Guid packageId, XmlPackageRoundTheme xmlTheme)
    {
        await SendUploadProgress(packageId, "Portal.ProcessingTheme", new { name = xmlTheme.Name }).ConfigureAwait(false);

        var theme = new PackageTheme
        {
            Id = Guid.NewGuid(),
            Name = xmlTheme.Name,
            Comments = xmlTheme.Info?.Comments
        };

        foreach (var xmlQuestion in xmlTheme.Questions.Question)
        {
            var question = await CreateQuestion(packageId, xmlQuestion).ConfigureAwait(false);
            theme.Questions.Add(question);
        }

        return theme;
    }

    private async Task<PackageQuestion> CreateQuestion(Guid packageId, XmlPackageRoundThemeQuestion xmlQuestion)
    {
        var question = new PackageQuestion
        {
            Id = Guid.NewGuid(),
            Answer = string.Join(", ", xmlQuestion.Right.Answer.Select(x => x.Trim())),
            Price = int.TryParse(xmlQuestion.Type?.Param?.FirstOrDefault(x => x.Name == "cost")?.Value, out var priceOverride)
                ? priceOverride
                : xmlQuestion.Price,
            DisplayPrice = xmlQuestion.Price,
            IsAuction = xmlQuestion.Type?.Name?.ToLower() == "auction",
            IsSponsored = xmlQuestion.Type?.Name?.ToLower() == "sponsored",
            IsSecretQuestion = string.Equals(xmlQuestion.Type?.Name, "cat", StringComparison.InvariantCultureIgnoreCase) ||
                string.Equals(xmlQuestion.Type?.Name, "bagcat", StringComparison.InvariantCultureIgnoreCase),
            SecretQuestionTheme = xmlQuestion.Type?.Param.FirstOrDefault(x => x.Name == "theme")?.Value,
            Comments = xmlQuestion.Info?.Comments
        };

        await AddQuestionParts(packageId, question, xmlQuestion).ConfigureAwait(false);

        return question;
    }

    private async Task AddQuestionParts(Guid packageId, PackageQuestion question, XmlPackageRoundThemeQuestion xmlQuestion)
    {
        var hasMarker = false;

        foreach (var atom in xmlQuestion.Scenario.Atom)
        {
            if (atom == null) continue;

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

            var (content, length) = await LoadContent(atom, packageId).ConfigureAwait(false);
            var part = new PackageQuestionPart
            {
                Content = content,
                Duration = length,
                MediaType = mediaType
            };

            if (hasMarker)
            {
                question.AnswerParts.Add(part);
            }
            else
            {
                question.QuestionParts.Add(part);
            }
        }
    }

    private async Task<(string?, int?)> LoadContent(XmlPackageRoundThemeQuestionAtom? atom, Guid packageId)
    {
        if (atom == null) return (null, null);

        var mediaType = atom.ToMediaType();
        var folder = mediaType.ToFolder();

        if (mediaType == QuestionMediaType.Marker || mediaType == QuestionMediaType.Say)
        {
            return (null, null);
        }

        if (mediaType == QuestionMediaType.Text)
        {
            return (atom.Text, null);
        }

        if (mediaType == QuestionMediaType.Image)
        {
            var path = Path.Combine(storageOptions.Value.Path, packageId.ToString(), folder, atom.Text);
            if (!File.Exists(path)) return (null, null);

            return ($"package/assets/{packageId}/{folder}/{atom.Text}", 3);
        }

        var mediaPath = Path.Combine(storageOptions.Value.Path, packageId.ToString(), folder, atom.Text);
        if (!File.Exists(mediaPath)) return (null, null);

        await SendUploadProgress(packageId, "Portal.DurationLookup", new { mediaType = mediaType.ToString() }).ConfigureAwait(false);

        var duration = GetDuration(mediaPath) ?? 20;

        return ($"package/assets/{packageId}/{folder}/{atom.Text}", duration);
    }

    private int? GetDuration(string path)
    {
        try
        {
            using var process = new Process();

            process.StartInfo = new ProcessStartInfo(storageOptions.Value.FfProbePath, $"-i {path} -show_format")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true
            };
            process.Start();
            process.WaitForExit();
            var output = process.StandardOutput.ReadToEnd();
            var durationMatch = _durationRegex.Matches(output).Single();
            return (int)Math.Ceiling(double.Parse(durationMatch.Groups[1].Value, CultureInfo.InvariantCulture));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not get duration for {Path}", storageOptions.Value.FfProbePath);
            return null;
        }
    }

    private async Task SendUploadProgress(Guid packageId, string message, object parameters)
    {
        await packageUploadHub.Clients.All.SendAsync("ProgressUpdate", new UploadProgressMessage
        {
            PackageId = packageId,
            Message = message,
            Parameters = parameters
        });
    }

    [GeneratedRegex("(Images|Video|Audio)/(.*)")]
    private static partial Regex FolderRegex();

    [GeneratedRegex("duration=([0-9|\\.]+)")]
    private static partial Regex DurationRegex();
}
