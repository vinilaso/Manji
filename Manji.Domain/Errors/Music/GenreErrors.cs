using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Music
{
    public static class GenreErrors
    {
        public static readonly Error TitleRequired = Error.Validation(
            "Genre.TitleRequired",
            "É necessário informar um título para o gênero musical."
        );
    }
}
