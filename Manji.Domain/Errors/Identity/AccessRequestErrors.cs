using Manji.Domain.Entities.Identity;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Identity
{
    public static class AccessRequestErrors
    {
        public static readonly Error NotFound = Error.NotFound(
            "AccessRequest.NotFound",
            "Não foi encontrada a solicitação de acesso com o ID informado."
        );

        public static readonly Error NotFoundByToken = Error.NotFound(
            "AccessRequest.NotFoundByToken",
            "Não foi encontrada a solicitação de acesso com o token informado."
        );

        public static readonly Error NotApproved = Error.Validation(
            "AccessRequest.NotApproved",
            "Só é possível criar um usuário a partir de uma solicitação de acesso aprovada."
        );

        public static Error InvalidAccessTransition(AccessRequestStatus current, AccessRequestStatus target) => Error.Validation(
            "AccessStatus.InvalidAccessTransition",
            $"Não é possível alterar a situação de uma solicitação de acesso de '{current}' para '{target}'."
        );
    }
}
