using Manji.Domain.Entities.Music;

namespace Manji.Domain.Abstractions.Music.Repositories
{
    public interface IMusicPreferencesRepository
    {
        Task<MusicPreferences?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task AddAsync(MusicPreferences preferences, CancellationToken cancellationToken = default);
    }
}
