using Manji.Domain.Abstractions.Files.Repositories;
using Manji.Domain.Entities.Files;
using Manji.Infrastructure.Database;

namespace Manji.Infrastructure.Repositories.Files
{
    internal sealed class StoredFileRepository(ManjiContext context) : AbstractRepository<StoredFile>(context), IStoredFileRepository
    {
    }
}