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

        public static readonly Error AlreadyInGroup = Error.Conflict(
            "Collection.AlreadyInGroup",
            "Esta coleção já pertence a um grupo. Para trocar, mova-a para outro grupo."
        );

        public static readonly Error NotInGroup = Error.Validation(
            "Collection.NotInGroup",
            "Esta coleção ainda não pertence a um grupo. Associe-a a um grupo primeiro."
        );

        public static readonly Error SameGroup = Error.Validation(
            "Collection.SameGroup",
            "A coleção já está neste grupo."
        );
        public static readonly Error EditNotAllowed = Error.Forbidden(
            "Collection.EditNotAllowed",
            "Você pode ver esta coleção, mas não pode alterá-la."
        );

        public static readonly Error GroupChangeNotAllowed = Error.Forbidden(
            "Collection.GroupChangeNotAllowed",
            "Só quem criou a coleção, um dono do grupo atual ou, para coleções sem grupo, o administrador pode trocar o grupo dela."
        );
    }
}
