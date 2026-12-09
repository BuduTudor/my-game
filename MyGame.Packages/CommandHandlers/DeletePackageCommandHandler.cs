using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Infrastructure.Services;
using MyGame.Packages.Contracts.Commands;

namespace MyGame.Packages.CommandHandlers;

public class DeletePackageCommandHandler(IDbContextFactory<MyGameContext> contextFactory, IStorageService storageService) : ICommandHandler<DeletePackageCommand>
{
    public async ValueTask<Unit> Handle(DeletePackageCommand command, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var package = await context
            .Packages
            .Where(x => x.Id == command.PackageId)
            .FirstOrDefaultAsync(cancellationToken);
        if (package == null) return Unit.Value;

        storageService.DeleteFile(package.UploadedPath);
        if (!string.IsNullOrEmpty(package.ProcessedPath))
        {
            storageService.DeleteDirectory(package.ProcessedPath);
        }

        context.Packages.Remove(package);
        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
