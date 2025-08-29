namespace MyGame.Packages.Xml;

public interface IPackageParserFactory
{
    IPackageParser? Create(string contentFilePath);
}