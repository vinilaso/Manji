namespace Manji.Application.Abstractions.Identity
{
    /// <summary>
    /// Token de acesso gerado no login.
    /// </summary>
    /// <param name="Value">Token JWT. Envie no cabeçalho Authorization, no formato "Bearer &lt;token&gt;".</param>
    /// <param name="ExpiresAt">Data e hora (UTC) em que o token expira.</param>
    /// <param name="ExpiresInMilliseconds">Validade do token, em milissegundos, contada a partir da emissão.</param>
    public sealed record AuthToken(string Value, DateTime ExpiresAt, long ExpiresInMilliseconds);
}
