using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Music
{
    public static class GenreErrors
    {
        public static readonly Error TitleRequired = Error.Validation(
            "Genre.TitleRequired",
            "É necessário informar um título para o gênero musical."
        );

        public static readonly Error ExternalIdRequired = Error.Validation(
            "Genre.ExternalIdRequired",
            "O ID externo do gênero musical é obrigatório."
        );

        public static readonly Error NotFromCatalog = Error.Validation(
            "Genre.NotFromCatalog",
            "Só é possível atualizar pelo catálogo um gênero musical que veio do catálogo."
        );

        public static readonly Error AlreadyFromCatalog = Error.Validation(
            "Genre.AlreadyFromCatalog",
            "O gênero musical já está ligado ao catálogo."
        );
    }
}
