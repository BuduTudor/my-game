using MyGame.Sessions.Hubs;
using System.Threading.Channels;

namespace MyGame.Sessions.Services;

internal interface ISessionMessageChannel
{
    Task Add(SessionHubMessage message, CancellationToken cancellationToken = default);
    ChannelReader<SessionHubMessage> ChannelReader { get; }
}
