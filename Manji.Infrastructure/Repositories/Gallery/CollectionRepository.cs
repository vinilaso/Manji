using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Entities.Gallery;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Gallery
{
    internal sealed class CollectionRepository(ManjiContext context) : AbstractRepository<Collection>(context), ICollectionRepository
    {
        public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return Set.AnyAsync(collection => collection.Name == name, cancellationToken);
        }

        public Task<Collection?> FindAndIncludeUserAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Set
                .Where(collection => collection.Id == id)
                .Include(collection => collection.CreatedBy)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
