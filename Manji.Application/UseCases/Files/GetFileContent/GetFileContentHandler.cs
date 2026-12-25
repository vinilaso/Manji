using Manji.Application.Abstractions.Files;
using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Files.Repositories;
using Manji.Domain.Entities.Files;
using Manji.Domain.Errors.Files;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Manji.Application.UseCases.Files.GetFileContent
{
    internal sealed class GetFileContentHandler(
        IUserContext userContext,
        IStoredFileRepository fileRepository,
        IFileStorage fileStorage,
        ILogger<GetFileContentHandler> logger) : IRequestHandler<GetFileContentQuery, Result<FileContent>>
    {
        public async Task<Result<FileContent>> Handle(GetFileContentQuery request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated)
                return UserErrors.AuthenticationRequired;

            if (await fileRepository.FindByIdAsync(request.FileId, cancellationToken) is not StoredFile file)
                return StoredFileErrors.NotFound;

            if (file.IsTemporary && file.UploadedById != userContext.Id)
                return StoredFileErrors.NotFound;

            if (fileStorage.OpenRead(file.StoragePath) is not Stream content)
            {
                logger.LogError("File {FileId} is registered but missing from storage at {StoragePath}.", file.Id, file.StoragePath);
                return StoredFileErrors.NotFound;
            }

            return new FileContent(content, file.ContentType, file.Sha256, file.UploadedAt);
        }
    }
}
