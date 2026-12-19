using Manji.Application.Abstractions.Email.DTOs;
using Manji.Infrastructure.Settings;

namespace Manji.Infrastructure.Email
{
    internal static class ResendPayloadMapper
    {
        internal static ResendSendPayload MapResend(this MailMessage message, EmailSettings settings)
        {
            return new ResendSendPayload(
                From: settings.From,
                To: [.. from r in message.To select r.Email],
                Subject: message.Subject,
                Html: message.IsHTML ? message.Body : null,
                Text: !message.IsHTML ? message.Body : null,
                MailTemplate: message.Template.MapTemplate()
            );
        }

        private static ResendMailTemplate? MapTemplate(this MailTemplate? template)
        {
            if (string.IsNullOrWhiteSpace(template?.Id))
                return null;

            return new ResendMailTemplate(
                Id: template.Id,
                Variables: template.Variables ?? new { }
            );
        }
    }
}
