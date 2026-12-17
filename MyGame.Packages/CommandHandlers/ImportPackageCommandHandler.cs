using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Database.Entities;
using MyGame.Infrastructure.Exceptions;
using MyGame.Infrastructure.Services;
using MyGame.Packages.Contracts.Commands;
using MyGame.Packages.Jobs;
using MyGame.Security.Contracts.Services;
using Quartz;

namespace MyGame.Packages.CommandHandlers;

public class ImportPackageCommandHandler(
    IDbContextFactory<MyGameContext> contextFactory,
    IStorageService storageService,
    IUserContext userContext,
    ISchedulerFactory schedulerFactory) : ICommandHandler<ImportPackageCommand, Guid>
{
    public async ValueTask<Guid> Handle(ImportPackageCommand command, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        using var stream = new MemoryStream();
        await command.File.CopyToAsync(stream, cancellationToken);
        stream.Position = 0;

        var checksum = storageService.ComputeHash(stream);
        var existingPackage = await GetPackageByChecksum(context, checksum);
        if (existingPackage != null) throw new ConflictException(existingPackage.Id, existingPackage.Name);

        stream.Position = 0;

        var uploadedPath = await storageService.SaveFileAsync("PackageSources", Guid.NewGuid().ToString(), stream);
        var package = new PackageEntity
        {
            Name = command.Name,
            UploadedAt = DateTimeOffset.UtcNow,
            UploadedPath = uploadedPath,
            ProcessingStatus = Database.Models.PackageProcessingStatus.Created,
            Checksum = checksum,
            UserId = userContext.Id
        };
        context.Packages.Add(package);
        await context.SaveChangesAsync(cancellationToken);

        var job = JobBuilder.Create<ImportPackageJob>()
            .WithIdentity("name", package.Id.ToString())
            .UsingJobData("packageId", package.Id)
            .Build();
        var trigger = TriggerBuilder.Create()
            .WithIdentity("name", package.Id.ToString())
            .WithSimpleSchedule()
            .StartNow()
            .Build();

        var scheduler = await schedulerFactory.GetScheduler(cancellationToken);
        await scheduler.ScheduleJob(job, trigger, cancellationToken: cancellationToken);

        return package.Id;
    }

    private static async Task<PackageEntity?> GetPackageByChecksum(MyGameContext context, string checksum) => await context
        .Packages
        .AsNoTracking()
        .Where(x => x.Checksum == checksum)
        .FirstOrDefaultAsync();
}
