using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Identity.RequestAccess;

namespace Manji.WebApp.Models.Identity
{
    /// <summary>
    /// Dados para solicitar acesso ao Manji.
    /// </summary>
    /// <param name="Email">E-mail de quem solicita o acesso. Será o login caso a solicitação seja aprovada.</param>
    /// <param name="Name">Nome de quem solicita o acesso, como deve aparecer no aplicativo.</param>
    public record RequestAccessRequest(
        [property: Required, EmailAddress, StringLength(256)] string Email,
        [property: Required, StringLength(255, MinimumLength = 1)] string Name)
    {
        internal RequestAccessCommand ToCommand()
        {
            return new RequestAccessCommand(Email.Trim(), Name.Trim());
        }
    }
}
