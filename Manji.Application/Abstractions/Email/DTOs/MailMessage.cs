namespace Manji.Application.Abstractions.Email.DTOs
{
    public sealed record MailMessage(
        IReadOnlyCollection<MailAddress> To,
        string Subject,
        string Body,
        bool IsHTML,
        MailTemplate? Template = null,
        IReadOnlyCollection<MailAttachment>? Attachments = null
    );
}
