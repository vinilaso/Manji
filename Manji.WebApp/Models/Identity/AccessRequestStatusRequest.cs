using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Identity.GetRequestAccessStatus;

namespace Manji.WebApp.Models.Identity
{
    /// <summary>
    /// Dados para consultar a situação de uma solicitação de acesso.
    /// </summary>
    /// <param name="Token">Token de acompanhamento enviado por e-mail ao solicitar o acesso (43 caracteres: 32 bytes aleatórios em Base64Url).</param>
    public record AccessRequestStatusRequest(
        [property: Required, StringLength(43, MinimumLength = 43)] string Token)
    {
        internal GetRequestAccessStatusQuery ToQuery()
        {
            return new GetRequestAccessStatusQuery(Token.Trim());
        }
    }
}
