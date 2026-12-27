using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.RemoveGroupMember
{
    internal sealed class RemoveGroupMemberHandler(
        IUserContext userContext,
        IGroupRepository groupRepository,
        IUnitOfWork uow) : IRequestHandler<RemoveGroupMemberCommand, Result>
    {
        public async Task<Result> Handle(RemoveGroupMemberCommand request, CancellationToken cancellationToken)
        {
            if (await groupRepository.FindWithMembersAsync(request.GroupId, cancellationToken) is not Group group
                || !group.IsMember(userContext.Id))
                return GroupErrors.NotFound;

            Result remove = group.RemoveMember(userContext.Id, request.UserId);

            if (remove.IsFailure)
                return remove.Error;

            await uow.CommitChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
