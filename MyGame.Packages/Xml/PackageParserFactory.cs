using Microsoft.Extensions.DependencyInjection;
using MyGame.Packages.Xml.Version4;
using MyGame.Packages.Xml.Version5;

namespace MyGame.Packages.Xml;

internal class PackageParserFactory(IServiceProvider serviceProvider) : IPackageParserFactory
{
    public IPackageParser? Create(string contentFilePath)
    {
        if (!File.Exists(contentFilePath)) return null;

        var content = File.ReadAllText(contentFilePath);
        
        if (content.Contains("version=\"5\"", StringComparison.CurrentCultureIgnoreCase)) return serviceProvider.GetRequiredService<Version5PackageParser>();

        return serviceProvider.GetRequiredService<Version4PackageParser>();
    }
}