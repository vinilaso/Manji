using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Manji.Infrastructure.Settings
{
    internal sealed class JWTSettings
    {
        public const string SectionName = "Jwt";

        [Required]
        public string Issuer { get; init; } = string.Empty;

        [Required]
        public string Audience { get; init; } = string.Empty;

        [Required]
        public string Key { get; init; } = string.Empty;

        public long LifetimeInMinutes { get; init; } = 30;

        public byte[] GetKeyBytes()
        {
            return Encoding.ASCII.GetBytes(Key);
        }
    }
}
