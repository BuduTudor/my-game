namespace MyGame.Packages.Tests.Xml;

public abstract class BasePackageParserTests(string fileName)
{
    protected string Content { get; private set; } = $"Xml/{fileName}";
}