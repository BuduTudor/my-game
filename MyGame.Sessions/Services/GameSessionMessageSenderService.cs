using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGame.Sessions.Contracts.Configuration;
using MyGame.Sessions.Hubs;

namespace MyGame.Sessions.Services;

internal class GameSessionMessageSenderService(
    ILogger<GameSessionMessageSenderService> logger,
    ISessionMessageChannel sessionMessageChannel,
    IHubContext<SessionHub> sessionHub,
    IOptions<SessionOptions> sessionOptions) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var tasks = new Task[sessionOptions.Value.HubWritersCount];
        for (var i = 0; i < tasks.Length; ++i)
        {
            var index = i;

            tasks[index] = Task.Run(() => SendMessagesAsync(index, stoppingToken), stoppingToken);
        }

        await Task.WhenAll(tasks);
    }

    private async Task SendMessagesAsync(int workerId, CancellationToken cancellationToken)
    {
        logger.LogInformation("Started session message sender worker {@Id}", workerId);

        while (await sessionMessageChannel.ChannelReader.WaitToReadAsync(cancellationToken))
        {
            while (sessionMessageChannel.ChannelReader.TryRead(out var message))
            {
                try
                {
                    await sessionHub.Clients.Groups(message.SessionId.ToString()).SendAsync(message.Name, message.Payload, cancellationToken);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to send message {@Name} to {@SessionId}", message.Name, message.SessionId);
                }
            }
        }
    }
}
