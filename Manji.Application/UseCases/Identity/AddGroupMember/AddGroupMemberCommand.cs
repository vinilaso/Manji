using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.AddGroupMember
{
    public sealed record AddGroupMemberCommand(Guid GroupId, string Email)
        : ICommand<Result<GroupResponse>>, ILoggedUserScopedRequest;
}
