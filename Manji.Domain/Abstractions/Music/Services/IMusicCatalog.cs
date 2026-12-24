using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Abstractions.Music.Services
{
    public interface IMusicCatalog
    {
        Task<Result<CatalogTrack>> FindTrackAsync(string title, string artistName, CancellationToken cancellationToken = default);
    }
}
