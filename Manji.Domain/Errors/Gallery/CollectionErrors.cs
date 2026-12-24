using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Gallery
{
    public static class CollectionErrors
    {
        public static readonly Error NotFound = Error.NotFound(
            "Collection.NotFound",
            "Não foi encontrada uma coleção com o ID informado."
        );

        public static readonly Error NameRequired = Error.Validation(
            "Collection.NameRequired",
            "É necessário informar o nome da coleção."
        );

        public static readonly Error DuplicateName = Error.Conflict(
            "Collection.DuplicateName",
            "Já existe uma coleção com este nome."
        );
    }
}
