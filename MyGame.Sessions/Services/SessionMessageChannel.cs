using MyGame.Sessions.Hubs;
using System.Threading.Channels;

namespace MyGame.Sessions.Services;

internal class SessionMessageChannel : ISessionMessageChannel
{
    private readonly Channel<SessionHubMessage> _channel = Channel.CreateBounded<SessionHubMessage>(new BoundedChannelOptions(20000) { FullMode = BoundedChannelFullMode.DropOldest });
    public ChannelReader<SessionHubMessage> ChannelReader => _channel.Reader;

    public async Task Add(SessionHubMessage message, CancellationToken cancellationToken = default)
    {
        await _channel.Writer.WriteAsync(message, cancellationToken);
    }
}
