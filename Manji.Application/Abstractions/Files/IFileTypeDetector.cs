namespace Manji.Application.Abstractions.Files
{
    public interface IFileTypeDetector
    {
        int HeaderLength { get; }
        DetectedFileType? Detect(ReadOnlySpan<byte> header);
    }
}
