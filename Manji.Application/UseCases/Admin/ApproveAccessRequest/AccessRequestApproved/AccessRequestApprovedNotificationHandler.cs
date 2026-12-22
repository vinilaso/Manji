using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Email.DTOs;
using Manji.Application.Abstractions.Email.Templates.AccessRequestApproved;
using Manji.Application.Abstractions.Links;
using MediatR;

namespace Manji.Application.UseCases.Admin.ApproveAccessRequest.AccessRequestApproved
{
    internal sealed class AccessRequestApprovedNotificationHandler(
        IAppLinkGenerator linkGenerator,
        IEmailQueue emailQueue) : INotificationHandler<AccessRequestApprovedNotification>
    {
        public async Task Handle(AccessRequestApprovedNotification notification, CancellationToken cancellationToken)
        {
            AccessRequestApprovedMailVariables variables = new(
                Name: notification.Name,
                Link: linkGenerator.AccessRequestPage(notification.Token)
            );

            MailMessage message = new MailMessageBuilder()
                .AddRecipient(notification.Email, notification.Name)
                .AddSubject("Sua solicitação de acesso ao Manji foi aprovada.")
                .AddTemplate(AccessRequestApprovedMailTemplate.Instance)
                .WithVariables(variables)
                .Build();

            await emailQueue.EnqueueAsync(message, cancellationToken);
        }
    }
}
