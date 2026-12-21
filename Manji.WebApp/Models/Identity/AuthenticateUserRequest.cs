using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Identity.AuthenticateUser;

namespace Manji.WebApp.Models.Identity
{
    /// <summary>
    /// Credenciais para entrar no Manji.
    /// </summary>
    /// <param name="Email">E-mail da conta.</param>
    /// <param name="Password">Senha da conta.</param>
    public sealed record AuthenticateUserRequest(
        [property: Required, EmailAddress, StringLength(256)] string Email,
        [property: Required, StringLength(128)] string Password)
    {
        internal AuthenticateUserCommand ToCommand()
        {
            return new(Email.Trim(), Password);
        }
    }
}
