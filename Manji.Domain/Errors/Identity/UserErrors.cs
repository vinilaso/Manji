using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Identity
{
    public static class UserErrors
    {
        public static readonly Error NotFound = Error.NotFound(
            "User.NotFound",
            "Não foi encontrado um usuário com o ID informado."
        );

        public static readonly Error NotFoundByEmail = Error.NotFound(
            "User.NotFoundByEmail",
            "Não foi encontrado um usuário com o e-mail informado."
        );

        public static readonly Error PasswordResetFailure = Error.Failure(
            "User.PasswordResetFailure",
            "Ocorreu um erro ao gerar o token de redefinição de senha."
        );

        public static readonly Error InvalidPasswordResetToken = Error.Validation(
            "User.InvalidPasswordResetToken",
            "O link de redefinição de senha é inválido, expirou ou já foi usado. Peça um novo link."
        );

        public static readonly Error AuthenticationRequired = Error.Unauthorized(
            "User.AuthenticationRequired",
            "É necessário estar autenticado."
        );

        public static readonly Error AdminRequired = Error.Forbidden(
            "User.AdminRequired",
            "É necessário ser administrador do sistema para performar esta ação."
        );

        public static readonly Error InvalidCredentials = Error.Unauthorized(
            "User.InvalidCredentials",
            "O e-mail ou a senha informados são inválidos."
        );
    }
}
