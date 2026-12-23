using Manji.Domain.Abstractions.Database;
using Manji.Domain.Entities.Music;

namespace Manji.Domain.Abstractions.Music.Repositories
{
    public interface IGenreRepository : IRepository<Genre>
    {
        Task<IReadOnlyList<Genre>> FindByExternalIdsAsync(IReadOnlyCollection<string> externalIds, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Genre>> FindByTitlesAsync(IReadOnlyCollection<string> titles, CancellationToken cancellationToken = default);
    }
}
