using System.ComponentModel.DataAnnotations;
using Manji.Application.UseCases.Identity.CompleteAccessRequest;

namespace Manji.WebApp.Models.Identity
{
    /// <summary>
    /// Dados para concluir uma solicitação de acesso aprovada e criar o usuário.
    /// </summary>
    /// <param name="Token">Token de acompanhamento enviado por e-mail ao solicitar o acesso (43 caracteres: 32 bytes aleatórios em Base64Url).</param>
    /// <param name="Password">Senha do novo usuário: ao menos 6 caracteres, com letra maiúscula, letra minúscula, número e símbolo.</param>
    public sealed record CompleteAccessRequestRequest(
        [property: Required, StringLength(43, MinimumLength = 43)] string Token,
        [property: Required, StringLength(128, MinimumLength = 6)] string Password)
    {
        internal CompleteAccessRequestCommand ToCommand()
        {
            return new(Token.Trim(), Password);
        }
    }
}
