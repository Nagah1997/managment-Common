using System.Threading.Channels;

namespace _4EPlatform.Application.ClientGrpc.Notification
{
    public class NotificationQueue
    {
        private readonly Channel<NotificationWorkItem> _channel = Channel.CreateUnbounded<NotificationWorkItem>(new UnboundedChannelOptions
        {
            SingleReader = true
        });

        public void Enqueue(NotificationWorkItem item)
        {
            _channel.Writer.TryWrite(item);
        }

        public IAsyncEnumerable<NotificationWorkItem> ReadAllAsync(
            CancellationToken cancellationToken)
        {
            return _channel.Reader.ReadAllAsync(cancellationToken);
        }
    }
}
