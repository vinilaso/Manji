using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Email.DTOs;
using Manji.Application.Abstractions.Links;
using MediatR;

namespace Manji.Application.UseCases.Identity.RequestAccess.AccessRequestTokenRenewed
{
    internal sealed class AccessRequestTokenRenewedHandler(IEmailQueue emailQueue, IAppLinkGenerator linkGenerator) : INotificationHandler<AccessRequestTokenRenewedEvent>
    {
        public async Task Handle(AccessRequestTokenRenewedEvent notification, CancellationToken cancellationToken)
        {
            string link = linkGenerator.AccessRequestPage(notification.Token);

            MailMessage message = new MailMessageBuilder()
                .AddRecipient(notification.Email, notification.Name)
                .AddSubject("Novo link para acompanhar seu pedido de acesso ao Manji")
                .AddPlainBody(
                    $"Olá, {notification.Name}.\n\n" +
                    "Você já tem um pedido de acesso ao Manji em análise. Este é o novo link para acompanhá-lo:\n\n" +
                    $"{link}\n\n" +
                    "O link enviado antes deixou de funcionar.\n\n" +
                    "Se não foi você que fez o pedido, ignore este e-mail.")
                .Build();

            await emailQueue.EnqueueAsync(message, cancellationToken);
        }
    }
}
