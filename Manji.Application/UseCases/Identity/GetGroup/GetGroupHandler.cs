using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.GetGroup
{
    internal sealed class GetGroupHandler(
        IUserContext userContext,
        IGroupRepository groupRepository) : IRequestHandler<GetGroupQuery, Result<GroupResponse>>
    {
        public async Task<Result<GroupResponse>> Handle(GetGroupQuery request, CancellationToken cancellationToken)
        {
            if (await groupRepository.FindWithMembersAsync(request.GroupId, cancellationToken) is not Group group
                || !group.IsMember(userContext.Id))
                return GroupErrors.NotFound;

            return GroupResponse.From(group, userContext.Id);
        }
    }
}
