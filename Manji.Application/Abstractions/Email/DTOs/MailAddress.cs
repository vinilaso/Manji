namespace Manji.Application.Abstractions.Email.DTOs
{
    public sealed record MailAddress(string Email, string? Name = null);
}
