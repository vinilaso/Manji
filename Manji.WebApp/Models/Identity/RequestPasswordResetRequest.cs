using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Identity.RequestPasswordReset;

namespace Manji.WebApp.Models.Identity
{
    /// <summary>
    /// Dados para solicitar a redefinição de senha.
    /// </summary>
    /// <param name="Email">E-mail da conta que terá a senha redefinida.</param>
    public sealed record RequestPasswordResetRequest(
        [property: Required, EmailAddress, StringLength(256)] string Email)
    {
        internal RequestPasswordResetCommand ToCommand()
        {
            return new(Email.Trim());
        }
    }
}
