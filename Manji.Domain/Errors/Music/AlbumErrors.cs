using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Music
{
    public static class AlbumErrors
    {
        public static readonly Error TitleRequired = Error.Validation(
            "Album.TitleRequired",
            "É necessário informar um título para o álbum."
        );

        public static readonly Error ExternalIdRequired = Error.Validation(
            "Album.ExternalIRequired",
            "O ID externo do álbum é obrigatório."
        );

        public static readonly Error NotFromCatalog = Error.Validation(
            "Album.NotFromCatalog",
            "Só é possível atualizar pelo catálogo um álbum que veio do catálogo."
        );
    }
}
