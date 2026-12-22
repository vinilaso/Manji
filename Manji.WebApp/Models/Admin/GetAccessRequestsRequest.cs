using Manji.Application.UseCases.Admin.GetAccessRequests;
using Manji.Domain.Entities.Identity;

namespace Manji.WebApp.Models.Admin
{
    /// <summary>
    /// Filtros da listagem de solicitações de acesso.
    /// </summary>
    /// <param name="Status">Situação das solicitações a listar: Pending, Approved ou Rejected.</param>
    public sealed record GetAccessRequestsRequest(AccessRequestStatus Status)
    {
        internal GetAccessRequestsCommand ToCommand()
        {
            return new(Status);
        }
    }
}
