using Manji.Domain.Abstractions.Music.Services;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Manji.Infrastructure.Services.Music.Deezer
{
    internal sealed class DeezerMusicCatalog(HttpClient httpClient, ILogger<DeezerMusicCatalog> logger) : IMusicCatalog
    {
        internal static readonly Uri BaseAddress = new("https://api.deezer.com/");

        private const int SearchLimit = 10;
        private const int MaxTermLength = 100;

        public async Task<Result<CatalogTrack>> FindTrackAsync(string title, string artistName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(artistName))
                return TrackErrors.MissingSearchTerms;

            string cleanTitle = CleanTerm(title);
            string cleanArtist = CleanTerm(artistName);

            string[] queries =
            [
                $"artist:\"{cleanArtist}\" track:\"{cleanTitle}\"",
                $"{cleanArtist} {cleanTitle}"
            ];

            foreach (string query in queries)
            {
                Result<IReadOnlyList<DeezerTrack>> candidates = await SearchAsync(query, cancellationToken);

                if (candidates.IsFailure)
                    return candidates.Error;

                if (SelectBestMatch(candidates.Value, cleanTitle, cleanArtist) is DeezerTrack match)
                    return ToCatalogTrack(match);
            }

            logger.LogInformation("Deezer has no match for {Artist} - {Title}.", cleanArtist, cleanTitle);
            return TrackErrors.NotFoundInCatalog;
        }

        public async Task<Result<CatalogTrack>> GetTrackAsync(string externalId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(externalId) || !externalId.All(char.IsAsciiDigit))
                return TrackErrors.NotFoundInCatalog;

            Result<DeezerTrackLookup> lookup = await GetAsync<DeezerTrackLookup>(DeezerApiPaths.FindTrack(externalId), cancellationToken);

            if (lookup.IsFailure)
                return lookup.Error;

            if (lookup.Value.Error is DeezerError error)
            {
                if (error.Code == DeezerError.DataNotFoundCode)
                    return TrackErrors.NotFoundInCatalog;

                logger.LogWarning("Deezer error {Code} ({Type}: {Message}) for track {ExternalId}.", error.Code, error.Type, error.Message, externalId);
                return TrackErrors.CatalogUnavailable;
            }

            DeezerTrack track = lookup.Value.ToTrack();

            if (track is not { Id: > 0, Title: not null, Artist: { Id: > 0, Name: not null } })
                return TrackErrors.NotFoundInCatalog;

            return ToCatalogTrack(track);
        }

        private async Task<Result<T>> GetAsync<T>(string path, CancellationToken cancellationToken) where T : class
        {
            try
            {
                using HttpResponseMessage response = await httpClient.GetAsync(path, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("Deezer returned HTTP {StatusCode} for {Path}.", (int)response.StatusCode, path);
                    return TrackErrors.CatalogUnavailable;
                }

                T? body = await response.Content.ReadFromJsonAsync<T>(cancellationToken);

                if (body is null)
                {
                    logger.LogWarning("Deezer returned an empty body for {Path}.", path);
                    return TrackErrors.CatalogUnavailable;
                }

                return body;
            }
            catch (HttpRequestException e)
            {
                logger.LogWarning(e, "Deezer request failed for {Path}.", path);
                return TrackErrors.CatalogUnavailable;
            }
            catch (TaskCanceledException e) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(e, "Deezer request timed out for {Path}.", path);
                return TrackErrors.CatalogUnavailable;
            }
            catch (JsonException e)
            {
                logger.LogWarning(e, "Deezer returned an unexpected body for {Path}.", path);
                return TrackErrors.CatalogUnavailable;
            }
        }

        private async Task<Result<IReadOnlyList<DeezerTrack>>> SearchAsync(string query, CancellationToken cancellationToken)
        {
            string path = DeezerApiPaths.SearchTracks(query, SearchLimit);

            Result<DeezerSearchResponse> response = await GetAsync<DeezerSearchResponse>(path, cancellationToken);

            if (response.IsFailure)
                return response.Error;

            if (response.Value.Error is DeezerError error)
            {
                if (error.Code == DeezerError.DataNotFoundCode)
                    return Result.Success<IReadOnlyList<DeezerTrack>>([]);

                if (error.Code == DeezerError.QuotaExceededCode)
                    logger.LogWarning("Deezer quota exceeded for {Path}.", path);
                else
                    logger.LogWarning("Deezer error {Code} ({Type}: {Message}) for {Path}.", error.Code, error.Type, error.Message, path);

                return TrackErrors.CatalogUnavailable;
            }

            return Result.Success(response.Value.Data ?? []);
        }

        private static DeezerTrack? SelectBestMatch(IReadOnlyList<DeezerTrack> candidates, string title, string artistName)
        {
            string expectedTitle = Normalize(title);
            string expectedArtist = Normalize(artistName);

            if (expectedTitle.Length == 0 || expectedArtist.Length == 0)
                return null;

            DeezerTrack? best = null;
            int bestScore = 0;

            foreach (DeezerTrack candidate in candidates)
            {
                int score = Score(candidate, expectedTitle, expectedArtist);

                if (score > bestScore)
                {
                    best = candidate;
                    bestScore = score;
                }
            }

            return best;
        }

        private static int Score(DeezerTrack candidate, string expectedTitle, string expectedArtist)
        {
            if (candidate is not { Id: > 0, Title: { } rawTitle, Artist: { Id: > 0, Name: { } rawArtist } })
                return 0;

            string artist = Normalize(rawArtist);
            string candidateTitle = Normalize(rawTitle);

            if (artist.Length == 0 || candidateTitle.Length == 0)
                return 0;

            if (artist != expectedArtist && !artist.Contains(expectedArtist) && !expectedArtist.Contains(artist))
                return 0;

            string shortTitle = Normalize(candidate.TitleShort ?? rawTitle);

            int score;

            if (candidateTitle == expectedTitle || shortTitle == expectedTitle)
                score = 4;
            else if (candidateTitle.StartsWith(expectedTitle, StringComparison.Ordinal) || expectedTitle.StartsWith(shortTitle, StringComparison.Ordinal))
                score = 2;
            else
                return 0;

            if (artist == expectedArtist)
                score += 2;

            if (!string.IsNullOrWhiteSpace(candidate.Preview))
                score += 1;

            return score;
        }

        private static CatalogTrack ToCatalogTrack(DeezerTrack track)
        {
            return new CatalogTrack(
                ExternalId: ToId(track.Id),
                Title: track.Title!.Trim(),
                Url: track.Link ?? $"https://www.deezer.com/track/{ToId(track.Id)}",
                DurationInSeconds: Math.Max(track.Duration, 0),
                PreviewUrl: NullIfBlank(track.Preview),
                Artist: new CatalogArtist(
                    ExternalId: ToId(track.Artist!.Id),
                    Name: track.Artist.Name!.Trim(),
                    PictureUrl: NullIfBlank(track.Artist.PictureMedium)),
                Album: track.Album is { Id: > 0, Title: { } albumTitle } && !string.IsNullOrWhiteSpace(albumTitle)
                    ? new CatalogAlbum(
                        ExternalId: ToId(track.Album.Id),
                        Title: albumTitle.Trim(),
                        PictureUrl: NullIfBlank(track.Album.CoverMedium))
                    : null
            );
        }

        private static string CleanTerm(string term)
        {
            string clean = string.Join(' ', term.Replace("\"", " ").Split(default(char[]), StringSplitOptions.RemoveEmptyEntries));
            return clean.Length > MaxTermLength ? clean[..MaxTermLength] : clean;
        }

        private static string Normalize(string value)
        {
            string decomposed = value.Normalize(NormalizationForm.FormD);
            StringBuilder builder = new(decomposed.Length);

            foreach (char character in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
                    continue;

                builder.Append(char.IsLetterOrDigit(character) ? char.ToLowerInvariant(character) : ' ');
            }

            return string.Join(' ', builder.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        private static string ToId(long id) => id.ToString(CultureInfo.InvariantCulture);

        private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private sealed record DeezerSearchResponse(
            [property: JsonPropertyName("data")] IReadOnlyList<DeezerTrack>? Data,
            [property: JsonPropertyName("error")] DeezerError? Error
        );

        private sealed record DeezerTrack(
            [property: JsonPropertyName("id")] long Id,
            [property: JsonPropertyName("title")] string? Title,
            [property: JsonPropertyName("title_short")] string? TitleShort,
            [property: JsonPropertyName("link")] string? Link,
            [property: JsonPropertyName("duration")] int Duration,
            [property: JsonPropertyName("preview")] string? Preview,
            [property: JsonPropertyName("artist")] DeezerArtist? Artist,
            [property: JsonPropertyName("album")] DeezerAlbum? Album
        );

        private sealed record DeezerArtist(
            [property: JsonPropertyName("id")] long Id,
            [property: JsonPropertyName("name")] string? Name,
            [property: JsonPropertyName("picture_medium")] string? PictureMedium
        );

        private sealed record DeezerAlbum(
            [property: JsonPropertyName("id")] long Id,
            [property: JsonPropertyName("title")] string? Title,
            [property: JsonPropertyName("cover_medium")] string? CoverMedium
        );

        private sealed record DeezerError(
            [property: JsonPropertyName("type")] string? Type,
            [property: JsonPropertyName("message")] string? Message,
            [property: JsonPropertyName("code")] int Code
        )
        {
            public const int DataNotFoundCode = 800;
            public const int QuotaExceededCode = 4;
        }

        private sealed record DeezerTrackLookup(
            [property: JsonPropertyName("id")] long Id,
            [property: JsonPropertyName("title")] string? Title,
            [property: JsonPropertyName("title_short")] string? TitleShort,
            [property: JsonPropertyName("link")] string? Link,
            [property: JsonPropertyName("duration")] int Duration,
            [property: JsonPropertyName("preview")] string? Preview,
            [property: JsonPropertyName("artist")] DeezerArtist? Artist,
            [property: JsonPropertyName("album")] DeezerAlbum? Album,
            [property: JsonPropertyName("error")] DeezerError? Error)
        {
            public DeezerTrack ToTrack() => new(Id, Title, TitleShort, Link, Duration, Preview, Artist, Album);
        }
    }
}
