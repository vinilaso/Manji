using Manji.Domain.Abstractions.Security;
using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Manji.Infrastructure.Services.Security
{
    internal sealed class SHA256SecureTokenGenerator : ISecureTokenGenerator
    {
        private const int TokenSizeInBytes = 32;

        public SecureToken Generate()
        {
            string value = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenSizeInBytes));
            return new SecureToken(value, Hash(value));
        }

        public string Hash(string token)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(hash);
        }
    }
}
