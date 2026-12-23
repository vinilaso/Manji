using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Music
{
    public static class ArtistErrors
    {
        public static readonly Error NameRequired = Error.Validation(
            "Artist.NameRequired",
            "O nome do artista é obrigatório."
        );

        public static readonly Error ExternalIdRequired = Error.Validation(
            "Artist.ExternalIdRequired",
            "O ID externo do artista é obrigatório."
        );

        public static readonly Error NotFromCatalog = Error.Validation(
            "Artist.NotFromCatalog",
            "Só é possível atualizar pelo catálogo um artista que veio do catálogo."
        );

        public static readonly Error AlreadyFromCatalog = Error.Validation(
            "Artist.AlreadyFromCatalog",
            "O artista já está ligado ao catálogo."
        );
    }
}
