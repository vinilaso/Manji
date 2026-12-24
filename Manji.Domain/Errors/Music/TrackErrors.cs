using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Music
{
    public static class TrackErrors
    {
        public static readonly Error TitleRequired = Error.Validation(
            "Track.TitleRequired",
            "É necessário informar o título da música."
        );

        public static readonly Error ExternalIdRequired = Error.Validation(
            "Track.ExternalIdRequired",
            "O ID externo da música é obrigatório."
        );

        public static readonly Error UrlRequired = Error.Validation(
            "Track.UrlRequired",
            "O link da música no catálogo é obrigatório."
        );

        public static readonly Error InvalidDuration = Error.Validation(
            "Track.InvalidDuration",
            "A duração da música não pode ser negativa."
        );

        public static readonly Error ArtistRequired = Error.Validation(
            "Track.ArtistRequired",
            "É necessário informar o artista da música."
        );

        public static readonly Error NotFromCatalog = Error.Validation(
            "Track.NotFromCatalog",
            "Só é possível atualizar pelo catálogo uma música que veio do catálogo."
        );

        public static readonly Error AlreadyFromCatalog = Error.Validation(
            "Track.AlreadyFromCatalog",
            "A música já está ligada ao catálogo."
        );
    }
}
