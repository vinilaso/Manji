using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Entities.Gallery;

namespace Manji.Domain.Abstractions.Gallery.Repositories
{
    public interface IMemoryRepository : IRepository<Memory>
    {
        Task<Memory?> FindWithDetailsAsync(Guid collectionId, Guid id, CancellationToken cancellationToken = default);
        Task<CollectionScope?> FindScopeByFileAsync(Guid fileId, CancellationToken cancellationToken = default);
    }
}
