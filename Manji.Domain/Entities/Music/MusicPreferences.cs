using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Music
{
    public sealed class MusicPreferences
    {
        public const int MaxArtists = 10;
        public const int MaxGenres = 5;

        private readonly List<FavoriteArtist> _artists = [];
        private readonly List<FavoriteGenre> _genres = [];

        public Guid UserId { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }

        public IReadOnlyList<FavoriteArtist> Artists => _artists;
        public IReadOnlyList<FavoriteGenre> Genres => _genres;

        public bool IsEmpty => _artists.Count == 0 && _genres.Count == 0;

        private MusicPreferences()
        {
        }

        public static MusicPreferences Create(Guid userId, DateTimeOffset now)
        {
            return new MusicPreferences
            {
                UserId = userId,
                UpdatedAt = now
            };
        }

        public Result Replace(IEnumerable<Guid> artistIds, IEnumerable<Guid> genreIds, DateTimeOffset now)
        {
            HashSet<Guid> artists = [.. artistIds];
            HashSet<Guid> genres = [.. genreIds];

            if (artists.Count > MaxArtists)
                return MusicPreferencesErrors.TooManyArtists;

            if (genres.Count > MaxGenres)
                return MusicPreferencesErrors.TooManyGenres;

            ReplaceArtists(artists, now);
            ReplaceGenres(genres, now);

            UpdatedAt = now;

            return Result.Success();
        }

        private void ReplaceArtists(HashSet<Guid> artistIds, DateTimeOffset now)
        {
            _artists.RemoveAll(favorite => !artistIds.Contains(favorite.ArtistId));

            HashSet<Guid> current = [.. _artists.Select(favorite => favorite.ArtistId)];

            foreach (Guid id in artistIds.Where(id => !current.Contains(id)))
                _artists.Add(FavoriteArtist.Create(UserId, id, now));
        }

        private void ReplaceGenres(HashSet<Guid> genreIds, DateTimeOffset now)
        {
            _genres.RemoveAll(favorite => !genreIds.Contains(favorite.GenreId));

            HashSet<Guid> current = [.. _genres.Select(favorite => favorite.GenreId)];

            foreach (Guid id in genreIds.Where(id => !current.Contains(id)))
                _genres.Add(FavoriteGenre.Create(UserId, id, now));
        }
    }
}
