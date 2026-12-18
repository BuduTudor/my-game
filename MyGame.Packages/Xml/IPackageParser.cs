using MyGame.Packages.Contracts.Models;

namespace MyGame.Packages.Xml;

public interface IPackageParser
{
    Task<Package?> ParseAsync(Guid packageId, string contentFilePath, Guid uploaderId = default);
}