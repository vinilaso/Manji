using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Music
{
    internal sealed class TrackRepository(ManjiContext context) : AbstractRepository<Track>(context), ITrackRepository
    {
        public Task<Track?> FindByExternalIdAsync(string externalId, CancellationToken cancellationToken = default)
        {
            return Set.FirstOrDefaultAsync(track => track.ExternalId == externalId, cancellationToken);
        }

        public Task<Track?> FindWithArtistAndAlbumAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Set
                .Include(track => track.Artist)
                .Include(track => track.Album)
                .FirstOrDefaultAsync(track => track.Id == id, cancellationToken);
        }
    }
}
