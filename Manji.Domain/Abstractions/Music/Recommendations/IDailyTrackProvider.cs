using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Abstractions.Music.Recommendations
{
    public interface IDailyTrackProvider
    {
        Task<Result<IReadOnlyList<DailyTrackSuggestion>>> SuggestTracksAsync(
            IReadOnlyList<string> favoriteArtists,
            IReadOnlyList<string> favoriteGenres,
            IReadOnlyList<DailyTrackSuggestion> recentTracks,
            CancellationToken cancellationToken = default);
    }
}
