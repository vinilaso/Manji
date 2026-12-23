using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Music
{
    internal sealed class GenreRepository(ManjiContext context) : AbstractRepository<Genre>(context), IGenreRepository
    {
        public async Task<IReadOnlyList<Genre>> FindByExternalIdsAsync(IReadOnlyCollection<string> externalIds, CancellationToken cancellationToken = default)
        {
            if (externalIds.Count == 0)
                return [];

            return await Set
                .Where(genre => genre.ExternalId != null && externalIds.Contains(genre.ExternalId))
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Genre>> FindByTitlesAsync(IReadOnlyCollection<string> titles, CancellationToken cancellationToken = default)
        {
            if (titles.Count == 0)
                return [];

            return await Set
                .Where(genre => titles.Contains(genre.Title))
                .ToListAsync(cancellationToken);
        }
    }
}
