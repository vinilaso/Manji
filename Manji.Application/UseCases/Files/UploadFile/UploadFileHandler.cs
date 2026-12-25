using Manji.Application.Abstractions.Files;
using Manji.Application.Abstractions.Identity;
using Manji.Application.Exceptions.Files;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Files.Repositories;
using Manji.Domain.Entities.Files;
using Manji.Domain.Errors.Files;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Files.UploadFile
{
    internal sealed class UploadFileHandler(
        IUserContext userContext,
        IFileTypeDetector typeDetector,
        IFileStorage fileStorage,
        IFileUploadLimits limits,
        IStoredFileRepository fileRepository,
        IUnitOfWork uow,
        TimeProvider timeProvider) : IRequestHandler<UploadFileCommand, Result<StoredFileResponse>>
    {
        public async Task<Result<StoredFileResponse>> Handle(UploadFileCommand request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated)
                return UserErrors.AuthenticationRequired;

            byte[] header = new byte[typeDetector.HeaderLength];
            int read = await request.Content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, cancellationToken);

            if (read == 0)
                return StoredFileErrors.Empty;

            if (typeDetector.Detect(header.AsSpan(0, read)) is not DetectedFileType type)
                return StoredFileErrors.UnsupportedFormat;

            long maxSize = limits.MaxSizeInBytesFor(type.Kind);

            Result<StoredContent> stored = await SaveAsync(
                new PrefixedStream(header.AsMemory(0, read), request.Content),
                type.Extension,
                maxSize,
                cancellationToken
            );

            if (stored.IsFailure)
                return stored.Error;

            FileDescriptor descriptor = new(
                Kind: type.Kind,
                StoragePath: stored.Value.StoragePath,
                OriginalFileName: Path.GetFileName(request.FileName ?? string.Empty).Trim(),
                ContentType: type.ContentType,
                SizeInBytes: stored.Value.SizeInBytes,
                Sha256: stored.Value.Sha256
            );

            Result<StoredFile> file = StoredFile.Create(descriptor, FileMetadata.Empty, userContext.Id, timeProvider.GetUtcNow());

            if (file.IsFailure)
            {
                await fileStorage.DeleteAsync(stored.Value.StoragePath, CancellationToken.None);
                return file.Error;
            }

            try
            {
                await fileRepository.AddAsync(file.Value, cancellationToken);
                await uow.CommitChangesAsync(cancellationToken);
            }
            catch
            {
                await fileStorage.DeleteAsync(stored.Value.StoragePath, CancellationToken.None);
                throw;
            }

            return StoredFileResponse.From(file.Value);
        }

        private async Task<Result<StoredContent>> SaveAsync(Stream content, string extension, long maxSize, CancellationToken cancellationToken)
        {
            try
            {
                return await fileStorage.SaveAsync(content, extension, maxSize, cancellationToken);
            }
            catch (FileTooLargeException)
            {
                return StoredFileErrors.TooLarge(maxSize);
            }
        }
    }
}
