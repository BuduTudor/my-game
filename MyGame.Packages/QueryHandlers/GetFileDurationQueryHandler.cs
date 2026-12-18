using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using Mediator;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGame.Infrastructure.Configuration;
using MyGame.Packages.Contracts.Queries;

namespace MyGame.Packages.QueryHandlers;

public partial class GetFileDurationQueryHandler(
    ILogger<GetFileDurationQueryHandler> logger,
    IOptions<StorageOptions> storageOptions) : IQueryHandler<GetFileDurationQuery, int?>
{
    private static readonly TimeSpan ProcessTimeout = TimeSpan.FromSeconds(30);
    private static readonly Regex DurationRegex = CreateDurationRegex();

    public async ValueTask<int?> Handle(GetFileDurationQuery query, CancellationToken cancellationToken)
    {
        Process? process = null;
        try
        {
            if (!File.Exists(query.FilePath)) return null;

            process = new Process();
            process.StartInfo = new ProcessStartInfo(storageOptions.Value.FfProbePath)
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                ArgumentList = { "-i", query.FilePath, "-show_format" }
            };
            process.Start();

            using var timeoutCts = new CancellationTokenSource(ProcessTimeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

            var outputTask = process.StandardOutput.ReadToEndAsync(linkedCts.Token);
            var errorTask = process.StandardError.ReadToEndAsync(linkedCts.Token);

            await process.WaitForExitAsync(linkedCts.Token);

            var output = await outputTask;
            var durationMatch = DurationRegex.Matches(output).SingleOrDefault();
            if (durationMatch is null)
            {
                logger.LogError("Could not find duration in ffprobe output for {Path}:\n{Output}\n{Error}", query.FilePath, output, await errorTask);
                return null;
            }
            return (int)Math.Ceiling(double.Parse(durationMatch.Groups[1].Value, CultureInfo.InvariantCulture));
        }
        catch (Exception ex)
        {
            if (process is { HasExited: false })
            {
                try
                {
                    process.Kill(entireProcessTree: true);
                }
                catch (Exception killException)
                {
                    logger.LogWarning(killException, "Could not kill ffprobe process for {Path}", query.FilePath);
                }
            }

            logger.LogError(ex, "Could not get duration for {Path}", query.FilePath);
            return null;
        }
    }

    [GeneratedRegex("duration=([0-9|\\.]+)")]
    private static partial Regex CreateDurationRegex();
}
