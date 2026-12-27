using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.RemoveGroupMember
{
    /// <summary>
    /// Remove um membro do grupo. Com o próprio ID, é sair do grupo.
    /// </summary>
    public sealed record RemoveGroupMemberCommand(Guid GroupId, Guid UserId)
        : ICommand<Result>, ILoggedUserScopedRequest;
}
