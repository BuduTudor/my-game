using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyGame.Infrastructure;
using MyGame.Security.Middlewares;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Configuration;
using MyGame.Sessions.Services;
using MyGame.Sessions.Validators;

namespace MyGame.Sessions;

public class Module : DependencyModule
{
    public override void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IValidator<CreateGameSessionCommand>, CreateGameSessionCommandValidator>();
        services.AddSingleton<ISessionMessageChannel, SessionMessageChannel>();
        services.AddSingleton<IGameSessionStorage, GameSessionStorage>();
        services.AddSingleton<ISessionEventsChannel, SessionEventsChannel>();

        services.AddHostedService<GameLogicBackgroundService>();
        services.AddHostedService<GameSessionMessageSenderService>();
        services.AddHostedService<GameSessionDatabasePersistenceService>();

        services.AddTransient<UserContextMiddleware>();

        services.Configure<SessionOptions>(configuration.GetSection(nameof(SessionOptions)));
    }
}
