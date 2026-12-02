using System.Threading.Channels;

namespace MyGame.Sessions.Services;

public interface ISessionEventsChannel
{
    Task Add(SessionEventsBatch eventsBatch, CancellationToken cancellationToken = default);
    ChannelReader<SessionEventsBatch> ChannelReader { get; }
}