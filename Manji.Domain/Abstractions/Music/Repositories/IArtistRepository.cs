using Manji.Domain.Abstractions.Database;
using Manji.Domain.Entities.Music;

namespace Manji.Domain.Abstractions.Music.Repositories
{
    public interface IArtistRepository : IRepository<Artist>
    {
        Task<IReadOnlyList<Artist>> FindByExternalIdsAsync(IReadOnlyCollection<string> externalIds, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Artist>> FindManualByNamesAsync(IReadOnlyCollection<string> names, CancellationToken cancellationToken = default);
    }
}
