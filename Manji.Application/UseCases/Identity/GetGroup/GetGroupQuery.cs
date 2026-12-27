using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.GetGroup
{
    public sealed record GetGroupQuery(Guid GroupId) : IQuery<Result<GroupResponse>>, ILoggedUserScopedRequest;
}
