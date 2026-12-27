using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.ChangeGroupMemberRole
{
    internal sealed class ChangeGroupMemberRoleHandler(
        IUserContext userContext,
        IGroupRepository groupRepository,
        IUnitOfWork uow) : IRequestHandler<ChangeGroupMemberRoleCommand, Result<GroupResponse>>
    {
        public async Task<Result<GroupResponse>> Handle(ChangeGroupMemberRoleCommand request, CancellationToken cancellationToken)
        {
            if (await groupRepository.FindWithMembersAsync(request.GroupId, cancellationToken) is not Group group
                || !group.IsMember(userContext.Id))
                return GroupErrors.NotFound;

            Result change = group.ChangeRole(userContext.Id, request.UserId, request.Role);

            if (change.IsFailure)
                return change.Error;

            await uow.CommitChangesAsync(cancellationToken);

            return GroupResponse.From(group, userContext.Id);
        }
    }
}
