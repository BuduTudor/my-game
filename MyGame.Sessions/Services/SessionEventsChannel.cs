using System.Threading.Channels;

namespace MyGame.Sessions.Services;

public class SessionEventsChannel : ISessionEventsChannel
{
    private readonly Channel<SessionEventsBatch> _channel = Channel.CreateUnbounded<SessionEventsBatch>();
    
    public async Task Add(SessionEventsBatch eventsBatch, CancellationToken cancellationToken = default)
    {
        await _channel.Writer.WriteAsync(eventsBatch, cancellationToken);
    }

    public ChannelReader<SessionEventsBatch> ChannelReader => _channel.Reader;
}