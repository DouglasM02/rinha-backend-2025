using System.Threading.Channels;

namespace AppRinha._4___Infrastructure.Messaging
{
    public class ChannelQueue<T>
    {
        private readonly Channel<T> _channel;

        public ChannelQueue()
        {
            var options = new UnboundedChannelOptions
            {
                SingleReader = false,
                SingleWriter = true
            };

            _channel = Channel.CreateUnbounded<T>(options);
        }

        public async Task EnqueueAsync(T item, CancellationToken cancellationToken = default)
        {
            await _channel.Writer.WriteAsync(item, cancellationToken);
        }

        public async Task<T> DequeueAsync(CancellationToken cancellationToken = default)
        {
            return await _channel.Reader.ReadAsync(cancellationToken);
        }

        public async Task<bool> WaitToReadAsync(CancellationToken cancellationToken = default)
        {
            return await _channel.Reader.WaitToReadAsync(cancellationToken);
        }

        public bool TryDequeue(out T item)
        {
            return _channel.Reader.TryRead(out item);
        }

    }
}
