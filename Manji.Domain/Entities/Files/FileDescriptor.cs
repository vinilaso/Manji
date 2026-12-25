namespace Manji.Domain.Entities.Files
{
    public sealed record FileDescriptor(
        FileKind Kind, 
        string StoragePath, 
        string OriginalFileName, 
        string ContentType,
        long SizeInBytes,
        string Sha256)
    {
        public string GetFileNameOrDefault(string defaultName)
        {
            return string.IsNullOrWhiteSpace(OriginalFileName) ? defaultName : OriginalFileName;
        }
    }
    ;
}
