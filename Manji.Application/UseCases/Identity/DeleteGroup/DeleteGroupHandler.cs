using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.DeleteGroup
{
    internal sealed class DeleteGroupHandler(
        IUserContext userContext,
        IGroupRepository groupRepository,
        IUnitOfWork uow) : IRequestHandler<DeleteGroupCommand, Result>
    {
        public async Task<Result> Handle(DeleteGroupCommand request, CancellationToken cancellationToken)
        {
            if (await groupRepository.FindWithMembersAsync(request.GroupId, cancellationToken) is not Group group
                || !group.IsMember(userContext.Id))
                return GroupErrors.NotFound;

            if (!group.IsOwner(userContext.Id))
                return GroupErrors.OwnerRequired;

            if (await groupRepository.HasCollectionsAsync(group.Id, cancellationToken))
                return GroupErrors.HasCollections;

            groupRepository.Remove(group);
            await uow.CommitChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
