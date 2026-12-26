using Manji.Application.Messaging;
using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Abstractions.Pagination;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Gallery.SearchCollections
{
    public sealed record SearchCollectionsQuery(CollectionFilter Filter, PageRequest Page) : IQuery<Result<PagedResult<CollectionThumbnailResponse>>>, ILoggedUserScopedRequest;
}
