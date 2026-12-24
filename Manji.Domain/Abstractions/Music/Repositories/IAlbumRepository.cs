using Manji.Domain.Abstractions.Database;
using Manji.Domain.Entities.Music;

namespace Manji.Domain.Abstractions.Music.Repositories
{
    public interface IAlbumRepository : IRepository<Album>
    {
        Task<Album?> FindByExternalIdAsync(string externalId, CancellationToken cancellationToken = default);
    }
}
