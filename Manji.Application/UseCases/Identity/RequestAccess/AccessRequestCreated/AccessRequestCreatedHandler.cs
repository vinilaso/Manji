using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Email.DTOs;
using MediatR;

namespace Manji.Application.UseCases.Identity.RequestAccess.AccessRequestCreated
{
    internal sealed class AccessRequestCreatedHandler(IEmailQueue emailQueue) : INotificationHandler<AccessRequestCreatedEvent>
    {
        public async Task Handle(AccessRequestCreatedEvent notification, CancellationToken cancellationToken)
        {
            MailMessage message = new MailMessageBuilder()
                .AddRecipient(notification.Email, notification.Name)
                .AddSubject("Teste - E-mails do Manji")
                .AddPlainBody($"Acesso ao Manji solicitado com sucesso. Token: {notification.Token}")
                .Build();

            await emailQueue.EnqueueAsync(message, cancellationToken);
        }
    }
}
