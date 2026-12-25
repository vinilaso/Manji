using Manji.Application.Abstractions.Files;
using Manji.Application.Exceptions.Files;
using Manji.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using System.Buffers;
using System.Globalization;
using System.Security.Cryptography;

namespace Manji.Infrastructure.Services.Files
{
    internal sealed class LocalFileStorage(IOptions<FileStorageSettings> settings, TimeProvider timeProvider) : IFileStorage
    {
        private const int BufferSize = 81920;
        private const string TemporarySuffix = ".uploading";

        private string Root
        {
            get
            {
                string root = Path.GetFullPath(settings.Value.RootPath);
                return root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
            }
        }

        public Task DeleteAsync(string storagePath, CancellationToken cancellationToken)
        {
            File.Delete(ResolveInsideRoot(storagePath));
            return Task.CompletedTask;
        }

        public Stream? OpenRead(string storagePath)
        {
            string path = ResolveInsideRoot(storagePath);

            return File.Exists(path)
                ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize)
                : null;
        }

        public async Task<StoredContent> SaveAsync(Stream content, string extension, long maxSizeInBytes, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(content);

            DateTimeOffset now = timeProvider.GetUtcNow();

            string relativePath = string.Join('/',
                now.ToString("yyyy", CultureInfo.InvariantCulture),
                now.ToString("MM", CultureInfo.InvariantCulture),
                $"{Guid.NewGuid():N}{extension}"
            );

            string finalPath = ResolveInsideRoot(relativePath);
            string temporaryPath = finalPath + TemporarySuffix;

            Directory.CreateDirectory(Path.GetDirectoryName(finalPath)!);

            using IncrementalHash sha256 = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            byte[] buffer = ArrayPool<byte>.Shared.Rent(BufferSize);
            long total = 0;

            try
            {
                await using (FileStream output = new(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, BufferSize, useAsync: true))
                {
                    int read;

                    while ((read = await content.ReadAsync(buffer.AsMemory(0, BufferSize), cancellationToken)) > 0)
                    {
                        total += read;

                        if (total > maxSizeInBytes)
                            throw new FileTooLargeException(maxSizeInBytes);

                        sha256.AppendData(buffer, 0, read);
                        await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                    }
                }

                File.Move(temporaryPath, finalPath);
            }
            catch
            {
                File.Delete(temporaryPath);
                throw;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }

            return new StoredContent(relativePath, total, Convert.ToHexStringLower(sha256.GetHashAndReset()));
        }

        private string ResolveInsideRoot(string relativePath)
        {
            string root = Root;
            string fullPath = Path.GetFullPath(Path.Combine(root, relativePath));

            if (!fullPath.StartsWith(root, StringComparison.Ordinal))
                throw new InvalidOperationException("The file path is outside the storage root.");

            return fullPath;
        }
    }
}
