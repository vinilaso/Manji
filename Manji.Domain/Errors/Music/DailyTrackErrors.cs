using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Music
{
    public static class DailyTrackErrors
    {
        public static readonly Error NotFound = Error.NotFound(
            "DailyTrack.NotFound",
            "A música do dia ainda não foi escolhida."
        );

        public static readonly Error MissingPreferences = Error.Validation(
            "DailyTrack.MissingPreferences",
            "Escolha ao menos um artista ou gênero favorito para receber a música do dia."
        );

        public static readonly Error NoPlayableTrack = Error.External(
            "DailyTrack.NoPlayableTrack",
            "Não foi possível encontrar uma música nova com prévia no Deezer. Tente de novo mais tarde."
        );
    }
}
