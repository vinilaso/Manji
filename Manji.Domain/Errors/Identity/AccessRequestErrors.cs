using Manji.Domain.Entities.Identity;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Identity
{
    public static class AccessRequestErrors
    {
        public static Error InvalidAccessTransition(AccessRequestStatus current, AccessRequestStatus target) => Error.Validation(
            "AccessStatus.InvalidAccessTransition",
            $"Não é possível alterar a situação de uma solicitação de acesso de '{current}' para '{target}'."
        );
    }
}
