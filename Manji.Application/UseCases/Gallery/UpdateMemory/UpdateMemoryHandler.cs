using Manji.Application.Abstractions.Identity;
using Manji.Application.Services.Gallery;
using Manji.Application.Services.Music;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Abstractions.Music.Services;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Entities.Music;
using Manji.Domain.Errors.Gallery;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Gallery.UpdateMemory
{
    internal sealed class UpdateMemoryHandler(
        IUserContext userContext,
        ICollectionAccess collectionAccess,
        ICollectionRepository collectionRepository,
        IMemoryRepository memoryRepository, 
        ITrackRepository trackRepository,
        IMusicCatalog musicCatalog,
        CatalogTrackImporter catalogTrackImporter,
        IUnitOfWork uow) : IRequestHandler<UpdateMemoryCommand, Result<MemoryResponse>>
    {
        public async Task<Result<MemoryResponse>> Handle(UpdateMemoryCommand request, CancellationToken cancellationToken)
        {
            if (request.TrackId is not null && !string.IsNullOrWhiteSpace(request.DeezerTrackId))
                return MemoryErrors.AmbiguousTrack;

            if (await collectionRepository.FindByIdAsync(request.CollectionId, cancellationToken) is not Collection collection
                || !await collectionAccess.CanViewAsync(collection, cancellationToken))
                return MemoryErrors.NotFound;

            if (!await collectionAccess.CanEditAsync(collection, cancellationToken))
                return CollectionErrors.EditNotAllowed;

            if (await memoryRepository.FindWithDetailsAsync(request.CollectionId, request.MemoryId, cancellationToken) is not Memory memory)
                return MemoryErrors.NotFound;

            if (memory.CreatedById != userContext.Id)
                return MemoryErrors.NotOwner;

            Result<Track?> track = await ResolveTrackAsync(request, cancellationToken);

            if (track.IsFailure)
                return track.Error;

            Result update = memory.Update(track.Value?.Id, request.Caption);

            if (update.IsFailure)
                return update.Error;

            await uow.CommitChangesAsync(cancellationToken);

            return MemoryResponse.From(memory, track.Value);
        }

        private async Task<Result<Track?>> ResolveTrackAsync(UpdateMemoryCommand request, CancellationToken cancellationToken)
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
