using Manji.Domain.Entities.Music;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Music
{
    public static class MusicPreferencesErrors
    {
        public static readonly Error TooManyArtists = Error.Validation(
            "MusicPreferences.TooManyArtists",
            $"É possível escolher no máximo {MusicPreferences.MaxArtists} artistas favoritos."
        );

        public static readonly Error TooManyGenres = Error.Validation(
            "MusicPreferences.TooManyGenres",
            $"É possível escolher no máximo {MusicPreferences.MaxGenres} gêneros favoritos."
        );
    }
}
