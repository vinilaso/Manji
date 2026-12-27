using Manji.Application.Abstractions.Identity;
using Manji.Application.Services.Gallery;
using Manji.Application.Services.Music;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Files.Repositories;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Abstractions.Music.Services;
using Manji.Domain.Entities.Files;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Entities.Music;
using Manji.Domain.Errors.Files;
using Manji.Domain.Errors.Gallery;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Gallery.CreateMemory
{
    internal sealed class CreateMemoryHandler(
        IUserContext userContext,
        ICollectionAccess collectionAccess,
        ICollectionRepository collectionRepository,
        IStoredFileRepository fileRepository,
        ITrackRepository trackRepository,
        IMemoryRepository memoryRepository,
        IMusicCatalog musicCatalog,
        CatalogTrackImporter catalogTrackImporter,
        IUnitOfWork uow,
        TimeProvider timeProvider) : IRequestHandler<CreateMemoryCommand, Result<MemoryResponse>>
    {
        public async Task<Result<MemoryResponse>> Handle(CreateMemoryCommand request, CancellationToken cancellationToken)
        {
            if (request.TrackId is not null && !string.IsNullOrWhiteSpace(request.DeezerTrackId))
                return MemoryErrors.AmbiguousTrack;

            if (await collectionRepository.FindByIdAsync(request.CollectionId, cancellationToken) is not Collection collection
                || !await collectionAccess.CanViewAsync(collection, cancellationToken))
                return CollectionErrors.NotFound;

            if (!await collectionAccess.CanEditAsync(collection, cancellationToken))
                return CollectionErrors.EditNotAllowed;

            if (await fileRepository.FindByIdAsync(request.FileId, cancellationToken) is not StoredFile file)
                return StoredFileErrors.NotFound;

            Result<Track?> track = await ResolveTrackAsync(request, cancellationToken);

            if (track.IsFailure)
                return track.Error;

            Result<Memory> memory = Memory.Create(
                collectionId: request.CollectionId,
                file: file,
                trackId: track.Value?.Id,
                caption: request.Caption,
                userId: userContext.Id,
                now: timeProvider.GetUtcNow());

            if (memory.IsFailure)
                return memory.Error;

            await memoryRepository.AddAsync(memory.Value, cancellationToken);
            await uow.CommitChangesAsync(cancellationToken);

            return MemoryResponse.From(memory.Value, track.Value);
        }

        private async Task<Result<Track?>> ResolveTrackAsync(CreateMemoryCommand request, CancellationToken cancellationToken)
        {
            if (request.TrackId is Guid trackId)
            {
                if (await trackRepository.FindWithArtistAndAlbumAsync(trackId, cancellationToken) is not Track existing)
                    return TrackErrors.NotFound;

                return Result.Success<Track?>(existing);
            }

            if (string.IsNullOrWhiteSpace(request.DeezerTrackId))
                return Result.Success(default(Track));

            Result<CatalogTrack> catalogTrack = await musicCatalog.GetTrackAsync(request.DeezerTrackId, cancellationToken);

            if (catalogTrack.IsFailure)
                return catalogTrack.Error;

            Result<ImportedTrack> imported = await catalogTrackImporter.ImportAsync(catalogTrack.Value, cancellationToken);

            if (imported.IsFailure)
                return imported.Error;

            return Result.Success<Track?>(imported.Value.Track);
        }
    }
}
