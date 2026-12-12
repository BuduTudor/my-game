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
    private static readonly Regex DurationRegex = CreateDurationRegex();
    
    public async ValueTask<int?> Handle(GetFileDurationQuery query, CancellationToken cancellationToken)
    {
        try
        {
            if (!File.Exists(query.FilePath)) return null;
            
            using var process = new Process();

            process.StartInfo = new ProcessStartInfo(storageOptions.Value.FfProbePath, $"-i {query.FilePath} -show_format")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true
            };
            process.Start();
            var output = await process.StandardOutput.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);
            var durationMatch = DurationRegex.Matches(output).SingleOrDefault();
            if (durationMatch is null)
            {
                logger.LogError("Could not find duration in ffprobe output for {Path}:\n{Output}", query.FilePath, output);
                return null;
            }
            return (int)Math.Ceiling(double.Parse(durationMatch.Groups[1].Value, CultureInfo.InvariantCulture));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not get duration for {Path}", query.FilePath);
            return null;
        }
    }
    
    [GeneratedRegex("duration=([0-9|\\.]+)")]
    private static partial Regex CreateDurationRegex();
}