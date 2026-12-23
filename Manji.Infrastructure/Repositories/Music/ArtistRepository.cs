using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Music
{
    internal sealed class ArtistRepository(ManjiContext context) : AbstractRepository<Artist>(context), IArtistRepository
    {
        public async Task<IReadOnlyList<Artist>> FindByExternalIdsAsync(IReadOnlyCollection<string> externalIds, CancellationToken cancellationToken = default)
        {
            if (externalIds.Count == 0)
                return [];

            return await Set
                .Where(artist => artist.ExternalId != null && externalIds.Contains(artist.ExternalId))
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Artist>> FindManualByNamesAsync(IReadOnlyCollection<string> names, CancellationToken cancellationToken = default)
        {
            if (names.Count == 0)
                return [];

            return await Set
                .Where(artist => artist.Origin == ResourceOrigin.Manual && names.Contains(artist.Name))
                .ToListAsync(cancellationToken);
        }
    }
}
