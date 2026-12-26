using Manji.Application.Abstractions.Identity;
using Manji.Application.Abstractions.Links;
using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Abstractions.Pagination;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Gallery.SearchCollections
{
    internal sealed class SearchCollectionsHandler(
        IUserContext userContext, 
        IAppLinkGenerator linkGenerator,
        ICollectionRepository collectionRepository) : IRequestHandler<SearchCollectionsQuery, Result<PagedResult<CollectionThumbnailResponse>>>
    {
        public async Task<Result<PagedResult<CollectionThumbnailResponse>>> Handle(SearchCollectionsQuery request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated)
                return UserErrors.AuthenticationRequired;

            PagedResult<CollectionSummary> page = await collectionRepository.SearchAsync(request.Filter, request.Page, cancellationToken);

            return page.Transform(summary => new CollectionThumbnailResponse(
                Id: summary.Id,
                Name: summary.Name,
                Description: summary.Description,
                CreatedBy: summary.CreatedBy,
                CreatedAt: summary.CreatedAt,
                MemoryCount: summary.MemoryCount,
                ThumbnailLinks: [.. summary.ThumbnailFileIds.Select(linkGenerator.FilePath)]
            ));
        }
    }
}
