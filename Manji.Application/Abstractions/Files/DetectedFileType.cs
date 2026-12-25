using Manji.Domain.Entities.Files;

namespace Manji.Application.Abstractions.Files
{
    public sealed record DetectedFileType(FileKind Kind, string ContentType, string Extension);
}
