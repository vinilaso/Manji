using Manji.Domain.Entities.Files;

namespace Manji.Application.Abstractions.Files
{
    public interface IFileUploadLimits
    {
        long MaxUploadSizeBytes { get; }
        long MaxSizeInBytesFor(FileKind kind);
    }
}
