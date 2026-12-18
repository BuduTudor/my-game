using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyGame.Database;
using MyGame.Database.Models;
using MyGame.Packages.Jobs;
using Quartz;

namespace MyGame.Packages.Services;

public class PackageImportRecoveryService(
    ILogger<PackageImportRecoveryService> logger,
    IDbContextFactory<MyGameContext> contextFactory,
    ISchedulerFactory schedulerFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(stoppingToken);

        var orphanedPackages = await context.Packages
            .Where(x => x.ProcessingStatus == PackageProcessingStatus.Created
                     || x.ProcessingStatus == PackageProcessingStatus.InProgress)
            .ToListAsync(stoppingToken);

        if (orphanedPackages.Count == 0) return;

        var scheduler = await schedulerFactory.GetScheduler(stoppingToken);
        foreach (var package in orphanedPackages)
        {
            var job = JobBuilder.Create<ImportPackageJob>()
                .WithIdentity("name", package.Id.ToString())
                .UsingJobData("packageId", package.Id)
                .UsingJobData("userId", package.UserId)
                .Build();
            var trigger = TriggerBuilder.Create()
                .WithIdentity("name", package.Id.ToString())
                .WithSimpleSchedule()
                .StartNow()
                .Build();

            await scheduler.ScheduleJob(job, trigger, cancellationToken: stoppingToken);
            logger.LogInformation("Re-queued import for orphaned package {PackageId} ({ProcessingStatus})", package.Id, package.ProcessingStatus);
        }
    }
}
