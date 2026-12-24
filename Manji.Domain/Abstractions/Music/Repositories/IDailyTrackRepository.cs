using Manji.Domain.Abstractions.Database;
using Manji.Domain.Entities.Music;

namespace Manji.Domain.Abstractions.Music.Repositories
{
    public interface IDailyTrackRepository : IRepository<DailyTrack>
    {
        /// <summary>
        /// Busca a música do dia do usuário na data informada, com a faixa, o artista e o álbum.
        /// </summary>
        Task<DailyTrack?> FindAsync(Guid userId, DateOnly date, CancellationToken cancellationToken = default);

        /// <summary>
        /// Busca as últimas músicas do dia do usuário, da mais recente para a mais antiga, com a faixa e o artista.
        /// </summary>
        Task<IReadOnlyList<DailyTrack>> GetHistoryAsync(Guid userId, int limit, CancellationToken cancellationToken = default);
    }
}
