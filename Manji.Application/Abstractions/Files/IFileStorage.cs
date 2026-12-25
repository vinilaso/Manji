namespace Manji.Application.Abstractions.Files
{
    public interface IFileStorage
    {
        Task<StoredContent> SaveAsync(Stream content, string extension, long maxSizeInBytes, CancellationToken cancellationToken = default);
        Stream? OpenRead(string storagePath);
        Task DeleteAsync(string storagePath, CancellationToken cancellationToken);
    }
}
