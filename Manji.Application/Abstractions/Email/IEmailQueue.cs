using Manji.Application.Abstractions.Email.DTOs;

namespace Manji.Application.Abstractions.Email
{
    public interface IEmailQueue
    {
        ValueTask EnqueueAsync(MailMessage message, CancellationToken cancellationToken = default);
        IAsyncEnumerable<MailMessage> DequeueAsync(CancellationToken cancellationToken = default);
    }
}
