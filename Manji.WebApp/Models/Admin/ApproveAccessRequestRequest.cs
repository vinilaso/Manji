using Manji.Application.UseCases.Admin.ApproveAccessRequest;

namespace Manji.WebApp.Models.Admin
{
    /// <summary>
    /// Dados para aprovar uma solicitação de acesso.
    /// </summary>
    /// <param name="AccessRequestId">ID da solicitação de acesso a aprovar.</param>
    public sealed record ApproveAccessRequestRequest(Guid AccessRequestId)
    {
        internal ApproveAccessRequestCommand ToCommand()
        {
            return new(AccessRequestId);
        }
    }
}
