using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Music
{
    internal sealed class AlbumRepository(ManjiContext context) : AbstractRepository<Album>(context), IAlbumRepository
    {
        public Task<Album?> FindByExternalIdAsync(string externalId, CancellationToken cancellationToken = default)
        {
            return Set.FirstOrDefaultAsync(album => album.ExternalId == externalId, cancellationToken);
        }
    }
}
