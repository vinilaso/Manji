using System.ComponentModel.DataAnnotations;

namespace Manji.Infrastructure.Settings
{
    internal sealed class FileStorageSettings
    {
        public const string SectionName = "FileStorage";

        [Required]
        public string RootPath { get; init; } = string.Empty;

        [Range(1, long.MaxValue)]
        public long MaxPhotoSizeInBytes { get; init; } = 20L * 1024 * 1024;

        [Range(1, long.MaxValue)]
        public long MaxVideoSizeInBytes { get; init; } = 95L * 1024 * 1024;
    }
}
