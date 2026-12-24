using Manji.Application.Abstractions.Identity;
using Manji.Application.Services;
using Manji.Application.Services.Music;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Music.Recommendations;
using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Abstractions.Music.Services;
using Manji.Domain.Entities.Music;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Music.DailyTracks.GenerateDailyTrack
{
    internal sealed class GenerateDailyTrackHandler(
        IUserContext userContext,
        IMusicPreferencesRepository preferencesRepository,
        IDailyTrackRepository dailyTrackRepository,
        IDailyTrackProvider provider,
        IMusicCatalog musicCatalog,
        CatalogTrackImporter catalogTrackImporter,
        IUnitOfWork uow,
        TimeProvider timeProvider) : IRequestHandler<GenerateDailyTrackCommand, Result<DailyTrackResponse>>
    {
        private const int HistoryLimit = 30;

        public async Task<Result<DailyTrackResponse>> Handle(GenerateDailyTrackCommand request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated)
                return UserErrors.AuthenticationRequired;

            Guid userId = userContext.Id;
            DateOnly today = AppCalendar.Today(timeProvider);

            DailyTrack? current = await dailyTrackRepository.FindAsync(userId, today, cancellationToken);

            if (!request.ReplaceCurrent && current is { Track: { Artist: Artist currentArtist } currentTrack })
                return DailyTrackResponse.From(current, currentTrack, currentArtist, currentTrack.Album);

            if (await preferencesRepository.FindByUserIdAsync(userId, cancellationToken) is not MusicPreferences preferences || preferences.IsEmpty)
                return DailyTrackErrors.MissingPreferences;

            IReadOnlyList<DailyTrack> history = await dailyTrackRepository.GetHistoryAsync(userId, HistoryLimit, cancellationToken);

            IReadOnlyList<DailyTrackSuggestion> recentTracks = [.. history
                .Where(item => item.Track?.Artist is not null)
                .Select(item => new DailyTrackSuggestion(item.Track!.Title, item.Track.Artist!.Name))];

            List<Artist> favoriteArtists = [.. preferences.Artists.Select(favorite => favorite.Artist).OfType<Artist>()];
            List<Genre> favoriteGenres = [.. preferences.Genres.Select(favorite => favorite.Genre).OfType<Genre>()];

            Result<IReadOnlyList<DailyTrackSuggestion>> suggestions = await provider.SuggestTracksAsync(
                [.. favoriteArtists.Select(artist => artist.Name)],
                [.. favoriteGenres.Select(genre => genre.Title)],
                recentTracks,
                cancellationToken);

            if (suggestions.IsFailure)
                return suggestions.Error;

            HashSet<string> recentTrackIds = [.. history
                .Select(item => item.Track?.ExternalId)
                .OfType<string>()];

            HashSet<string> favoriteArtistIds = [.. favoriteArtists
                .Select(artist => artist.ExternalId)
                .OfType<string>()];

            Result<CatalogTrack> catalogTrack = await FindFirstPlayableTrackAsync(suggestions.Value, recentTrackIds, favoriteArtistIds, cancellationToken);

            if (catalogTrack.IsFailure)
                return catalogTrack.Error;

            Result<ImportedTrack> imported = await catalogTrackImporter.ImportAsync(catalogTrack.Value, cancellationToken);

            if (imported.IsFailure)
                return imported.Error;

            DateTimeOffset now = timeProvider.GetUtcNow();
            DailyTrack dailyTrack;

            if (current is not null)
            {
                current.Replace(imported.Value.Track.Id, now);
                dailyTrack = current;
            }
            else
            {
                dailyTrack = DailyTrack.Create(userId, today, imported.Value.Track.Id, now);
                await dailyTrackRepository.AddAsync(dailyTrack, cancellationToken);
            }

            await uow.CommitChangesAsync(cancellationToken);

            return DailyTrackResponse.From(dailyTrack, imported.Value.Track, imported.Value.Artist, imported.Value.Album);
        }

        private async Task<Result<CatalogTrack>> FindFirstPlayableTrackAsync(
            IReadOnlyList<DailyTrackSuggestion> suggestions,
            HashSet<string> recentTrackIds,
            HashSet<string> favoriteArtistIds,
            CancellationToken cancellationToken)
        {
            foreach (DailyTrackSuggestion suggestion in suggestions)
            {
                Result<CatalogTrack> found = await musicCatalog.FindTrackAsync(suggestion.TrackTitle, suggestion.ArtistName, cancellationToken);

                if (found.IsFailure)
                {
                    if (found.Error == TrackErrors.CatalogUnavailable)
                        return found.Error;

                    continue;
                }

                CatalogTrack track = found.Value;

                if (!track.HasPreview)
                    continue;

                if (recentTrackIds.Contains(track.ExternalId) || favoriteArtistIds.Contains(track.Artist.ExternalId))
                    continue;

                return track;
            }

            return DailyTrackErrors.NoPlayableTrack;
        }
    }
}
