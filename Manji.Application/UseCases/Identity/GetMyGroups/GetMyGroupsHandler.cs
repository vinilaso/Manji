using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Identity.DTOs;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.GetMyGroups
{
    internal sealed class GetMyGroupsHandler(
        IUserContext userContext,
        IGroupRepository groupRepository)
        : IRequestHandler<GetMyGroupsQuery, Result<IReadOnlyList<GroupSummaryResponse>>>
    {
        public async Task<Result<IReadOnlyList<GroupSummaryResponse>>> Handle(GetMyGroupsQuery request, CancellationToken cancellationToken)
        {
            IReadOnlyList<GroupSummary> groups = await groupRepository.FindByMemberAsync(userContext.Id, cancellationToken);
            return Result.Success<IReadOnlyList<GroupSummaryResponse>>([.. groups.Select(GroupSummaryResponse.From)]);
        }
    }
}
