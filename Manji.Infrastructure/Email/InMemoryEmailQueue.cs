using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Email.DTOs;
using System.Threading.Channels;

namespace Manji.Infrastructure.Email
{
    internal sealed class InMemoryEmailQueue(int capacity) : IEmailQueue
    {
        private readonly Channel<MailMessage> _channel = Channel.CreateBounded<MailMessage>(new BoundedChannelOptions(capacity)
        { 
            FullMode = BoundedChannelFullMode.Wait
        });

        public IAsyncEnumerable<MailMessage> DequeueAsync(CancellationToken cancellationToken = default)
        {
            return _channel.Reader.ReadAllAsync(cancellationToken);
        }

        public ValueTask EnqueueAsync(MailMessage message, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(message);
            return _channel.Writer.WriteAsync(message, cancellationToken);
        }
    }
}
