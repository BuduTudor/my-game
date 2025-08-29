using MyGame.Packages.Contracts.Models;

namespace MyGame.Packages.Xml;

public interface IPackageParser
{
    Task<Package?> ParseAsync(string contentFilePath);
}