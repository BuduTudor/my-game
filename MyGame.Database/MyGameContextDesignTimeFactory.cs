using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MyGame.Database;

public class MyGameContextDesignTimeFactory : IDesignTimeDbContextFactory<MyGameContext>
{
    public MyGameContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<MyGameContext>();
        optionsBuilder.UseNpgsql(configuration.GetConnectionString("MyGameDatabase"));

        return new MyGameContext(optionsBuilder.Options);
    }
}
