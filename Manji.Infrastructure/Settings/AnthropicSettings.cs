using System.ComponentModel.DataAnnotations;

namespace Manji.Infrastructure.Settings
{
    internal sealed class AnthropicSettings
    {
        internal const string SectionName = "Anthropic";

        [Required]
        public string ApiKey { get; init; } = string.Empty;

        [Required]
        public string Model { get; init; } = string.Empty;

        [Required]
        public string Version { get; init; } = string.Empty;

        public int MaxTokens { get; init; } = 10024;
    }
}
