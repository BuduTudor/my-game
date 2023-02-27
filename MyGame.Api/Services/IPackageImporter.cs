using MyGame.Api.Entities;

namespace MyGame.Api.Services
{
    public interface IPackageImporter
    {
        Task<PackageEntity> Import(string archivePath, string packageName, Guid userId);
    }
}
