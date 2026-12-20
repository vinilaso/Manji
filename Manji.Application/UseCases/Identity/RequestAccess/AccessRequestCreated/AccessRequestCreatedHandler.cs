using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Email.DTOs;
using Manji.Application.Abstractions.Email.Templates.AccessRequest;
using Manji.Application.Abstractions.Links;
using MediatR;

namespace Manji.Application.UseCases.Identity.RequestAccess.AccessRequestCreated
{
    internal sealed class AccessRequestCreatedHandler(IEmailQueue emailQueue, IAppLinkGenerator linkGenerator) : INotificationHandler<AccessRequestCreatedEvent>
    {
        public async Task Handle(AccessRequestCreatedEvent notification, CancellationToken cancellationToken)
        {
            AccessRequestMailVariables variables = new(
                Name: notification.Name,
                Link: linkGenerator.AccessRequestPage(notification.Token)
            );

            MailMessage message = new MailMessageBuilder()
                .AddRecipient(notification.Email, notification.Name)
                .AddSubject("Seu pedido de acesso ao Manji")
                .AddTemplate(AccessRequestMailTemplate.Instance)
                .WithVariables(variables)
                .Build();

            await emailQueue.EnqueueAsync(message, cancellationToken);
        }
    }
}
