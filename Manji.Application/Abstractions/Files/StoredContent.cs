namespace Manji.Application.Abstractions.Files
{
    public sealed record StoredContent(string StoragePath, long SizeInBytes, string Sha256);
}
