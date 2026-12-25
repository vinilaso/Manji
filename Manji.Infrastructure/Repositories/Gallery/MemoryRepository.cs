using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Entities.Gallery;
using Manji.Infrastructure.Database;

namespace Manji.Infrastructure.Repositories.Gallery
{
    internal sealed class MemoryRepository(ManjiContext context) : AbstractRepository<Memory>(context), IMemoryRepository
    {
    }
}
