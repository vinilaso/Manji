using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.UpdateGroup
{
    public sealed record UpdateGroupCommand(Guid GroupId, string Name, string? Description)
        : ICommand<Result<GroupResponse>>, ILoggedUserScopedRequest;
}
