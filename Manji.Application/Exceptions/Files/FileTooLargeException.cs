namespace Manji.Application.Exceptions.Files
{
    public sealed class FileTooLargeException(long maxSizeInBytes) : Exception($"The content exceeds the limit of {maxSizeInBytes} bytes.")
    {
        public long MaxSizeInBytes { get; } = maxSizeInBytes;
    }
}
