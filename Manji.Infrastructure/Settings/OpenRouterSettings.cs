using System.ComponentModel.DataAnnotations;

namespace Manji.Infrastructure.Settings
{
    internal sealed class OpenRouterSettings
    {
        public const string SectionName = "OpenRouterSettings";

        [Required]
        public string ApiKey { get; init; } = string.Empty;

        [Required, MinLength(1)]
        public List<string> Models { get; init; } = [];
    }
}
