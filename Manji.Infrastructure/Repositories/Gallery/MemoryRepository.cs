using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Entities.Gallery;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Gallery
{
    internal sealed class MemoryRepository(ManjiContext context) : AbstractRepository<Memory>(context), IMemoryRepository
    {
        public Task<CollectionScope?> FindScopeByFileAsync(Guid fileId, CancellationToken cancellationToken = default)
        {
            return Set
                .Where(memory => memory.FileId == fileId)
                .Select(memory => new CollectionScope(memory.CollectionId, memory.Collection!.GroupId, memory.CreatedById))
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<Memory?> FindWithDetailsAsync(Guid collectionId, Guid id, CancellationToken cancellationToken = default)
        {
            return Set
                .Where(memory => memory.Id == id && memory.CollectionId == collectionId)
                .Include(memory => memory.File)
                .Include(memory => memory.Track)
                    .ThenInclude(track => track!.Artist)
                .Include(memory => memory.Track)
                    .ThenInclude(track => track!.Album)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
