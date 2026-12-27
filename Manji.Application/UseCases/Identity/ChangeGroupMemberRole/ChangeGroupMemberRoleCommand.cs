using Manji.Application.Messaging;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.ChangeGroupMemberRole
{
    public sealed record ChangeGroupMemberRoleCommand(Guid GroupId, Guid UserId, GroupRole Role)
        : ICommand<Result<GroupResponse>>, ILoggedUserScopedRequest;
}
