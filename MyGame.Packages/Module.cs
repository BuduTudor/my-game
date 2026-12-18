using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyGame.Infrastructure;
using MyGame.Packages.Services;
using MyGame.Packages.Xml;
using MyGame.Packages.Xml.Version4;
using MyGame.Packages.Xml.Version5;

namespace MyGame.Packages;

public class Module : DependencyModule
{
    public override void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IPackageParserFactory, PackageParserFactory>();
        services.AddTransient<Version4PackageParser>();
        services.AddTransient<Version5PackageParser>();
        services.AddHostedService<PackageImportRecoveryService>();
    }
}
