using Manji.Domain.Entities.Identity;

namespace Manji.Application.UseCases.Identity.GetRequestAccessStatus
{
    /// <summary>
    /// Situação de uma solicitação de acesso, sem dados pessoais de quem a fez.
    /// </summary>
    /// <param name="Status">Situação da solicitação: pendente, aprovada ou recusada.</param>
    /// <param name="RequestedAt">Data e hora (UTC) em que a solicitação foi registrada.</param>
    /// <param name="DecidedAt">Data e hora (UTC) da aprovação ou da recusa. Vazio enquanto a solicitação estiver pendente.</param>
    public sealed record AccessRequestStatusResponse(
        AccessRequestStatus Status,
        DateTimeOffset RequestedAt,
        DateTimeOffset? DecidedAt
    )
    {
        public static AccessRequestStatusResponse From(AccessRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            return new AccessRequestStatusResponse(
                Status: request.Status,
                RequestedAt: request.RequestedAt,
                DecidedAt: request.DecidedAt
            );
        }
    }
}
