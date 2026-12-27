using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.CreateGroup
{
    public sealed record CreateGroupCommand(string Name, string? Description)
        : ICommand<Result<Guid>>, ILoggedUserScopedRequest;
}
