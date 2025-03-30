using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Infrastructure.Services;
using MyGame.Packages.Contracts.Commands;

namespace MyGame.Packages.CommandHandlers;

public class DeletePackageCommandHandler(MyGameContext myGameContext, IStorageService storageService) : ICommandHandler<DeletePackageCommand>
{
    public async ValueTask<Unit> Handle(DeletePackageCommand command, CancellationToken cancellationToken)
    {
        var package = await myGameContext
            .Packages
            .Where(x => x.Id == command.PackageId)
            .FirstOrDefaultAsync(cancellationToken);
        if (package == null) return Unit.Value;

        storageService.DeleteFile(package.UploadedPath);
        if (!string.IsNullOrEmpty(package.ProcessedPath))
        {
            storageService.DeleteDirectory(package.ProcessedPath);
        }

        myGameContext.Packages.Remove(package);
        await myGameContext.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
