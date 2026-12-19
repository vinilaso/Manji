namespace Manji.Application.Abstractions.Email.DTOs
{
    public sealed record MailAttachment(
        string Content,
        string FileName,
        MailAttachtmentDisposition Disposition,
        string? IdHtml = null
    );

    public enum MailAttachtmentDisposition
    {
        Attachment,
        Inline
    }
}
