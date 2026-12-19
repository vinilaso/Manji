using System.ComponentModel.DataAnnotations;

namespace Manji.Infrastructure.Settings
{
    internal sealed class EmailSettings
    {
        public const string SectionName = "Email";

        [Required]
        public string ApiKey { get; init; } = string.Empty;

        [Required]
        public string From { get; init; } = string.Empty;

        public string? ReplyTo { get; init; }
    }
}
