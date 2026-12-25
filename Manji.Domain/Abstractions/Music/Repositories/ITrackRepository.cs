using Manji.Domain.Abstractions.Database;
using Manji.Domain.Entities.Music;

namespace Manji.Domain.Abstractions.Music.Repositories
{
    public interface ITrackRepository : IRepository<Track>
    {
        Task<Track?> FindByExternalIdAsync(string externalId, CancellationToken cancellationToken = default);
        Task<Track?> FindWithArtistAndAlbumAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
