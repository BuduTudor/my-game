using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyGame.Infrastructure.Middlewares;
using MyGame.Infrastructure.Services;

namespace MyGame.Infrastructure;

public class Module : DependencyModule
{
    public override void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IStorageService, StorageService>();
        services.AddTransient<ExceptionMiddleware>();
        services.AddHttpContextAccessor();
        services.AddSingleton(TimeProvider.System);
    }
}
