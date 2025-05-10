using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MyGame.Database;

public class MyGameContextDesignTimeFactory : IDesignTimeDbContextFactory<MyGameContext>
{
    public MyGameContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
        var configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .AddJsonFile("../MyGame.Api/appsettings.json", optional: true)
            .AddJsonFile($"../MyGame.Api/appsettings.{environment}.json", optional: true)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<MyGameContext>();
        optionsBuilder.UseNpgsql(configuration.GetConnectionString("MyGameDatabase"));

        return new MyGameContext(optionsBuilder.Options);
    }
}
