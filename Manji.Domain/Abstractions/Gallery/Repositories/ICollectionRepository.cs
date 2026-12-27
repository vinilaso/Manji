using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Abstractions.Pagination;
using Manji.Domain.Entities.Gallery;

namespace Manji.Domain.Abstractions.Gallery.Repositories
{
    public interface ICollectionRepository : IRepository<Collection>
    {
        Task<bool> ExistsByNameAsync(Guid? groupId, string name, Guid? exceptId = null, CancellationToken cancellationToken = default);
        Task<Collection?> FindAndIncludeUserAsync(Guid id, CancellationToken cancellationToken = default);
        Task<PagedResult<CollectionSummary>> SearchAsync(CollectionFilter filter, CollectionViewer viewer, PageRequest page, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<CollectionSummary>> FindUngroupedAsync(CollectionViewer viewer, CancellationToken cancellationToken = default);
    }
}
