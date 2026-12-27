using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Identity.GetMyGroups
{
    public sealed record GetMyGroupsQuery : IQuery<Result<IReadOnlyList<GroupSummaryResponse>>>, ILoggedUserScopedRequest;
}
