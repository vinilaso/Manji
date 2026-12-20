using System.ComponentModel.DataAnnotations;

namespace Manji.WebApp.Settings
{
    internal sealed class AppSettings
    {
        public const string SectionName = "App";

        [Required, Url]
        public string PublicUrl { get; init; } = string.Empty;
    }
}
