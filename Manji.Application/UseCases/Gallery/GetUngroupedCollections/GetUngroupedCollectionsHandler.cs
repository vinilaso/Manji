using Manji.Application.Abstractions.Links;
using Manji.Application.Services.Gallery;
using Manji.Application.UseCases.Gallery.SearchCollections;
using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Gallery.GetUngroupedCollections
{
    internal sealed class GetUngroupedCollectionsHandler(
        ICollectionAccess collectionAccess,
        ICollectionRepository collectionRepository,
        IAppLinkGenerator linkGenerator) : IRequestHandler<GetUngroupedCollectionsQuery, Result<IReadOnlyList<CollectionThumbnailResponse>>>
    {
        public async Task<Result<IReadOnlyList<CollectionThumbnailResponse>>> Handle(GetUngroupedCollectionsQuery request, CancellationToken cancellationToken)
        {
            IReadOnlyList<CollectionSummary> collections = await collectionRepository.FindUngroupedAsync(collectionAccess.Viewer, cancellationToken);

            return Result.Success<IReadOnlyList<CollectionThumbnailResponse>>(
                [.. collections.Select(summary => CollectionThumbnailResponse.From(summary, linkGenerator))]);
        }
    }
}
