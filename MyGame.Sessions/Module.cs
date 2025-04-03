using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyGame.Infrastructure;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;
using MyGame.Sessions.Validators;

namespace MyGame.Sessions;

public class Module : DependencyModule
{
    public override void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IGameCoordinator, GameCoordinator>();
        services.AddTransient<IValidator<CreateGameSessionCommand>, CreateGameSessionCommandValidator>();
    }
}
