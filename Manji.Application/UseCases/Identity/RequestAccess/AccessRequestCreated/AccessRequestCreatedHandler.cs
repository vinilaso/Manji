using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Email.DTOs;
using Manji.Application.Abstractions.Links;
using MediatR;

namespace Manji.Application.UseCases.Identity.RequestAccess.AccessRequestCreated
{
    internal sealed class AccessRequestCreatedHandler(IEmailQueue emailQueue, IAppLinkGenerator linkGenerator) : INotificationHandler<AccessRequestCreatedEvent>
    {
        public async Task Handle(AccessRequestCreatedEvent notification, CancellationToken cancellationToken)
        {
            string link = linkGenerator.AccessRequestPage(notification.Token);

            MailMessage message = new MailMessageBuilder()
                .AddRecipient(notification.Email, notification.Name)
                .AddSubject("Seu pedido de acesso ao Manji")
                .AddPlainBody(
                    $"Olá, {notification.Name}.\n\n" +
                    "Recebemos seu pedido de acesso ao Manji. Acompanhe a situação pelo link abaixo:\n\n" +
                    $"{link}\n\n" +
                    "Quando o pedido for aprovado, é por esse mesmo link que você vai criar sua senha.\n\n" +
                    "Se não foi você que fez o pedido, ignore este e-mail.")
                .Build();

            await emailQueue.EnqueueAsync(message, cancellationToken);
        }
    }
}
