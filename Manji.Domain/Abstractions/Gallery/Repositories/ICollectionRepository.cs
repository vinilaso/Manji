using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Abstractions.Pagination;
using Manji.Domain.Entities.Gallery;

namespace Manji.Domain.Abstractions.Gallery.Repositories
{
    public interface ICollectionRepository : IRepository<Collection>
    {
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<Collection?> FindAndIncludeUserAsync(Guid id, CancellationToken cancellationToken = default);
        Task<PagedResult<CollectionSummary>> SearchAsync(CollectionFilter filter, PageRequest page, CancellationToken cancellationToken = default);
    }
}
