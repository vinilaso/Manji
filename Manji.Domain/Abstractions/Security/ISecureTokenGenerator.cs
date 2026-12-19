namespace Manji.Domain.Abstractions.Security
{
    public interface ISecureTokenGenerator
    {
        SecureToken Generate();
        string Hash(string token);
    }
}
