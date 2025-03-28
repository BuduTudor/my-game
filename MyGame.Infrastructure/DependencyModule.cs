using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MyGame.Infrastructure;

public abstract class DependencyModule
{
    public abstract void ConfigureServices(IServiceCollection services, IConfiguration configuration);
}
