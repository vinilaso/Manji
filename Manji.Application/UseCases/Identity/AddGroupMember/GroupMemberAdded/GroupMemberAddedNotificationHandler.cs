using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Email.DTOs;
using Manji.Application.Abstractions.Email.Templates.GroupMemberAdded;
using Manji.Application.Abstractions.Links;
using MediatR;
using System.Net;

namespace Manji.Application.UseCases.Identity.AddGroupMember.GroupMemberAdded
{
    internal sealed class GroupMemberAddedNotificationHandler(IAppLinkGenerator linkGenerator, IEmailQueue emailQueue) : INotificationHandler<GroupMemberAddedNotification>
    {
        public async Task Handle(GroupMemberAddedNotification notification, CancellationToken cancellationToken)
        {
            string groupLink = linkGenerator.GroupPage(notification.GroupId);

            string sanitizedName = HTMLSanitizeText(notification.UserName);
            string sanitizedGroupName = HTMLSanitizeText(notification.GroupName);
            string sanitizedAddedBy = HTMLSanitizeText(notification.AddedBy);

            MailMessage message = new MailMessageBuilder()
                .AddRecipient(notification.UserEmail, notification.UserName)
                .AddSubject($"Você foi adicionado ao grupo {notification.GroupName}.")
                .AddTemplate(GroupMemberAddedMailTemplate.Instance)
                .WithVariables(new GroupMemberAddedMailVariables(sanitizedName, sanitizedAddedBy, sanitizedGroupName, groupLink))
                .Build();

            await emailQueue.EnqueueAsync(message, cancellationToken);
        }

        private static string HTMLSanitizeText(string text)
        {
            return WebUtility.HtmlEncode(text);
        }
    }
}
