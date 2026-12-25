using Manji.Application.Abstractions.Files;
using Manji.Domain.Entities.Files;
using Manji.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace Manji.Infrastructure.Services.Files
{
    internal sealed class FileUploadLimits(IOptions<FileStorageSettings> settings) : IFileUploadLimits
    {
        public long MaxUploadSizeBytes => Math.Max(settings.Value.MaxPhotoSizeInBytes, settings.Value.MaxVideoSizeInBytes);

        public long MaxSizeInBytesFor(FileKind kind)
        {
            return kind switch
            {
                FileKind.Video => settings.Value.MaxVideoSizeInBytes,
                FileKind.Photo => settings.Value.MaxPhotoSizeInBytes,
                _ => throw new NotSupportedException()
            };
        }
    }
}
