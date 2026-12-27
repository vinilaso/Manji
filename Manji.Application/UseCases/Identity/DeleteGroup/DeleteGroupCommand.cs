using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.DeleteGroup
{
    public sealed record DeleteGroupCommand(Guid GroupId) : ICommand<Result>, ILoggedUserScopedRequest;
}
