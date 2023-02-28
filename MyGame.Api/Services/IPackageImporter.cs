using MyGame.Api.Entities;

namespace MyGame.Api.Services;

public interface IPackageImporter
{
    Task<PackageEntity> ImportAsync(string archivePath, string packageName, Guid userId, CancellationToken cancellationToken);
}
