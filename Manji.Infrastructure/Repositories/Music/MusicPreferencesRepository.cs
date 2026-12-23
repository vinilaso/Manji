using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Music
{
    internal sealed class MusicPreferencesRepository(ManjiContext context) : IMusicPreferencesRepository
    {
        public Task<MusicPreferences?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return context.Set<MusicPreferences>()
                .Include(preferences => preferences.Artists)
                    .ThenInclude(favorite => favorite.Artist)
                .Include(preferences => preferences.Genres)
                    .ThenInclude(favorite => favorite.Genre)
                .AsSplitQuery()
                .FirstOrDefaultAsync(preferences => preferences.UserId == userId, cancellationToken);
        }

        public async Task AddAsync(MusicPreferences preferences, CancellationToken cancellationToken = default)
        {
            await context.Set<MusicPreferences>().AddAsync(preferences, cancellationToken);
        }
    }
}
