namespace Manji.Domain.Abstractions.Security
{
    public sealed record SecureToken(string Value, string Hash);
}
