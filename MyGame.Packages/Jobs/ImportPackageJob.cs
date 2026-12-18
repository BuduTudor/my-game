using Ionic.Zip;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGame.Database;
using MyGame.Database.Entities;
using MyGame.Infrastructure.Configuration;
using MyGame.Packages.Contracts.Messages;
using MyGame.Packages.Hubs;
using Quartz;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using MyGame.Packages.Xml;

namespace MyGame.Packages.Jobs;

public partial class ImportPackageJob(
    ILogger<ImportPackageJob> logger,
    MyGameContext myGameContext,
    IHubContext<PackageUploadHub> packageUploadHub,
    IOptions<StorageOptions> storageOptions,
    IPackageParserFactory packageParserFactory) : IJob
{
    private const string ContentFileName = "content.xml";
    private static readonly Regex FolderRegex = CreateFolderRegex();

    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        var packageId = context.JobDetail.JobDataMap.Get<Guid>("packageId");
        var userId = context.JobDetail.JobDataMap.Get<Guid>("userId");

        var package = await myGameContext.Packages.Where(x => x.Id == packageId).FirstOrDefaultAsync(cancellationToken);
        if (package == null) return;

        try
        {
            package.ProcessingStatus = Database.Models.PackageProcessingStatus.InProgress;
            await myGameContext.SaveChangesAsync(cancellationToken);

            var contentFilePath = UnzipPackageContents(package);
            if (File.Exists(package.UploadedPath))
            {
                File.Delete(package.UploadedPath);
            }
            var packageParser = packageParserFactory.Create(contentFilePath);
            if (packageParser == null)
            {
                package.ProcessingMessage = "No package parser found";
                package.ProcessedAt = DateTimeOffset.UtcNow;
                package.ProcessingStatus = Database.Models.PackageProcessingStatus.Failed;
                await myGameContext.SaveChangesAsync(cancellationToken);
                await SendUploadProgress(packageId, userId, "Portal.Failed", new object());
                return;
            }

            var parsedPackage = await packageParser.ParseAsync(packageId, contentFilePath, userId);
            if (parsedPackage == null)
            {
                package.ProcessingMessage = "Could not parse package";
                package.ProcessedAt = DateTimeOffset.UtcNow;
                package.ProcessingStatus = Database.Models.PackageProcessingStatus.Failed;
                await myGameContext.SaveChangesAsync(cancellationToken);
                await SendUploadProgress(packageId, userId, "Portal.Failed", new object());
                return;
            }

            parsedPackage.Id = packageId;
            parsedPackage.Name = package.Name;
            
            package.PackageJson = JsonSerializer.Serialize(parsedPackage);
            package.ProcessedAt = DateTimeOffset.UtcNow;
            package.ProcessingStatus = Database.Models.PackageProcessingStatus.Completed;
            await myGameContext.SaveChangesAsync(cancellationToken);

            await SendUploadProgress(packageId, userId, "Portal.Finished", new object());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected exception occurred");
            await SendUploadProgress(packageId, userId, "Portal.UnexpectedProcessingError", new object());
            package.ProcessedAt = DateTimeOffset.UtcNow;
            package.ProcessingMessage = ex.Message;
            package.ProcessingStatus = Database.Models.PackageProcessingStatus.Failed;
            await myGameContext.SaveChangesAsync(cancellationToken);
        }
    }

    private string UnzipPackageContents(PackageEntity package)
    {
        using var zipFile = ZipFile.Read(package.UploadedPath);
        var files = zipFile.ToList();

        var contentFile = files.FirstOrDefault(x => x.FileName == ContentFileName);
        if (contentFile == null)
        {
            // send a message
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
                var matches = FolderRegex.Match(zip.FileName);
                if (!matches.Success) continue;

                var prefix = matches.Groups[1].Value;
                var fileName = matches.Groups[2].Value;
                var newFileName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";

                zip.FileName = $"{prefix}/{newFileName}";
                var previousFileName = Uri.UnescapeDataString(fileName);
                content.Replace($">{previousFileName}<", $">{newFileName}<");
                content.Replace($"{prefix}/{previousFileName}", zip.FileName);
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

    private async Task SendUploadProgress(Guid packageId, Guid userId, string message, object parameters)
    {
        await packageUploadHub.Clients.User(userId.ToString()).SendAsync("ProgressUpdate", new UploadProgressMessage
        {
            PackageId = packageId,
            Message = message,
            Parameters = parameters
        });
    }

    [GeneratedRegex("(Images|Video|Audio|Html)/(.*)")]
    private static partial Regex CreateFolderRegex();

}
