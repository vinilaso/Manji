using Manji.Application.Abstractions.Links;
using Manji.Application.Services.Gallery;
using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Abstractions.Pagination;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Gallery.SearchCollections
{
    internal sealed class SearchCollectionsHandler(
        ICollectionAccess collectionAccess,
        IAppLinkGenerator linkGenerator,
        ICollectionRepository collectionRepository) : IRequestHandler<SearchCollectionsQuery, Result<PagedResult<CollectionThumbnailResponse>>>
    {
        public async Task<Result<PagedResult<CollectionThumbnailResponse>>> Handle(SearchCollectionsQuery request, CancellationToken cancellationToken)
        {
            PagedResult<CollectionSummary> page = await collectionRepository.SearchAsync(request.Filter, collectionAccess.Viewer, request.Page, cancellationToken);

            return page.Transform(summary => CollectionThumbnailResponse.From(summary, linkGenerator));
        }
    }
}