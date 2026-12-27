using Manji.Domain.Entities.Identity;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Identity
{
    public static class GroupErrors
    {
        public static readonly Error NotFound = Error.NotFound(
            "Group.NotFound",
            "Não foi encontrado um grupo com o ID informado."
        );

        public static readonly Error NameRequired = Error.Validation(
            "Group.NameRequired",
            "É necessário informar o nome do grupo."
        );

        public static readonly Error NameTooLong = Error.Validation(
            "Group.NameTooLong",
            $"O nome do grupo pode ter no máximo {Group.MaxNameLength} caracteres."
        );

        public static readonly Error DescriptionTooLong = Error.Validation(
            "Group.DescriptionTooLong",
            $"A descrição do grupo pode ter no máximo {Group.MaxDescriptionLength} caracteres."
        );

        public static readonly Error OwnerRequired = Error.Forbidden(
            "Group.OwnerRequired",
            "Só um dono do grupo pode fazer esta alteração."
        );

        public static readonly Error AlreadyMember = Error.Conflict(
            "Group.AlreadyMember",
            "Este usuário já faz parte do grupo."
        );

        public static readonly Error MemberNotFound = Error.NotFound(
            "Group.MemberNotFound",
            "Este usuário não faz parte do grupo."
        );

        public static readonly Error LastOwner = Error.Conflict(
            "Group.LastOwner",
            "O grupo precisa ter pelo menos um dono. Torne outro membro dono antes de continuar."
        );

        public static readonly Error HasCollections = Error.Conflict(
            "Group.HasCollections",
            "Só é possível excluir um grupo sem coleções. Mova ou exclua as coleções dele antes."
        );

        public static readonly Error UserNotFound = Error.NotFound(
            "Group.UserNotFound",
            "Não foi possível adicionar este e-mail ao grupo. Confira se a pessoa já tem conta no Manji."
        );
    }
}