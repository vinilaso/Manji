using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Entities.Music;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Music
{
    internal sealed class DailyTrackRepository(ManjiContext context) : AbstractRepository<DailyTrack>(context), IDailyTrackRepository
    {
        public Task<DailyTrack?> FindAsync(Guid userId, DateOnly date, CancellationToken cancellationToken = default)
        {
            return Set
                .Include(dailyTrack => dailyTrack.Track)
                    .ThenInclude(track => track!.Artist)
                .Include(dailyTrack => dailyTrack.Track)
                    .ThenInclude(track => track!.Album)
                .FirstOrDefaultAsync(dailyTrack => dailyTrack.UserId == userId && dailyTrack.Date == date, cancellationToken);
        }

        public async Task<IReadOnlyList<DailyTrack>> GetHistoryAsync(Guid userId, int limit, CancellationToken cancellationToken = default)
        {
            return await Set
                .AsNoTracking()
                .Include(dailyTrack => dailyTrack.Track)
                    .ThenInclude(track => track!.Artist)
                .Where(dailyTrack => dailyTrack.UserId == userId)
                .OrderByDescending(dailyTrack => dailyTrack.Date)
                .Take(limit)
                .ToListAsync(cancellationToken);
        }
    }
}
