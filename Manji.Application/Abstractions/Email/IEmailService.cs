using Manji.Application.Abstractions.Email.DTOs;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.Abstractions.Email
{
    public interface IEmailService
    {
        Task<Result> SendMessageAsync(MailMessage message, CancellationToken cancellationToken = default);
    }
}
