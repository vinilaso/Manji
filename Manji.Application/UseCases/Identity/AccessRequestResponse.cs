using Manji.Domain.Entities.Identity;

namespace Manji.Application.UseCases.Identity
{
    /// <summary>
    /// Solicitação de acesso registrada.
    /// </summary>
    /// <param name="Id">Identificador da solicitação.</param>
    /// <param name="Email">E-mail informado na solicitação.</param>
    /// <param name="Name">Nome informado na solicitação.</param>
    /// <param name="RequestedAt">Data e hora (UTC) em que a solicitação foi registrada.</param>
    /// <param name="Status">Situação da solicitação: pendente, aprovada ou recusada.</param>
    /// <param name="DecidedAt">Data e hora (UTC) da aprovação ou da recusa. Enquanto a solicitação estiver pendente, não tem significado.</param>
    public record class AccessRequestResponse(
        Guid Id,
        string Email,
        string Name,
        DateTime RequestedAt,
        AccessRequestStatus Status,
        DateTime DecidedAt
    )
    {
        /// <summary>
        /// Cria a resposta a partir de uma solicitação de acesso.
        /// </summary>
        public static AccessRequestResponse From(AccessRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            return new AccessRequestResponse(
                Id: request.Id,
                Email: request.Email,
                Name: request.Name,
                RequestedAt: request.RequestedAt,
                Status: request.Status,
                DecidedAt: request.DecidedAt
            );
        }
    }
}
