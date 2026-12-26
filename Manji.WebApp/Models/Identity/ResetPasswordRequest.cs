using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Identity.ResetPassword;

namespace Manji.WebApp.Models.Identity
{
    /// <summary>
    /// Dados para criar uma nova senha a partir do link de redefinição enviado por e-mail.
    /// </summary>
    /// <param name="Email">E-mail da conta, que vem no link de redefinição.</param>
    /// <param name="Token">Token de redefinição, que vem no link enviado por e-mail.</param>
    /// <param name="Password">Nova senha: ao menos 6 caracteres, com letra maiúscula, letra minúscula, número e símbolo.</param>
    public sealed record ResetPasswordRequest(
        [property: Required, EmailAddress, StringLength(256)] string Email,
        [property: Required, StringLength(1024)] string Token,
        [property: Required, StringLength(128, MinimumLength = 6)] string Password)
    {
        internal ResetPasswordCommand ToCommand()
        {
            return new(Email.Trim(), Token.Trim(), Password);
        }
    }
}
