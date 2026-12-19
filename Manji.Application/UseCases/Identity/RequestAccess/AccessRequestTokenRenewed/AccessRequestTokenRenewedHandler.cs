using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Email.DTOs;
using MediatR;

namespace Manji.Application.UseCases.Identity.RequestAccess.AccessRequestTokenRenewed
{
    internal sealed class AccessRequestTokenRenewedHandler(IEmailQueue emailQueue) : INotificationHandler<AccessRequestTokenRenewedEvent>
    {
        public async Task Handle(AccessRequestTokenRenewedEvent notification, CancellationToken cancellationToken)
        {
            MailMessage message = new MailMessageBuilder()
                .AddRecipient(notification.Email, notification.Name)
                .AddSubject("Teste - E-mails do Manji")
                .AddPlainBody($"Você já tem uma solicitação de acesso ao Manji em análise. Novo token de acompanhamento: {notification.Token}")
                .Build();

            await emailQueue.EnqueueAsync(message, cancellationToken);
        }
    }
}
