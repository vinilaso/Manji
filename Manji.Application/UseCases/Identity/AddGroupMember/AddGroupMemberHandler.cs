using Manji.Application.Abstractions.Identity;
using Manji.Application.UseCases.Identity.AddGroupMember.GroupMemberAdded;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.AddGroupMember
{
    internal sealed class AddGroupMemberHandler(
        IUserContext userContext,
        IGroupRepository groupRepository,
        IUserRepository userRepository,
        IUnitOfWork uow,
        IPublisher publisher,
        TimeProvider timeProvider) : IRequestHandler<AddGroupMemberCommand, Result<GroupResponse>>
    {
        public async Task<Result<GroupResponse>> Handle(AddGroupMemberCommand request, CancellationToken cancellationToken)
        {
            if (await groupRepository.FindWithMembersAsync(request.GroupId, cancellationToken) is not Group group
                || !group.IsMember(userContext.Id))
                return GroupErrors.NotFound;

            if (!group.IsOwner(userContext.Id))
                return GroupErrors.OwnerRequired;

            if (await userRepository.FindByEmailAsync(EmailAddress.Normalize(request.Email), cancellationToken) is not User user)
                return GroupErrors.UserNotFound;

            Result add = group.AddMember(userContext.Id, user.Id, timeProvider.GetUtcNow());

            if (add.IsFailure)
                return add.Error;

            await uow.CommitChangesAsync(cancellationToken);
            await publisher.Publish(new GroupMemberAddedNotification(user.Email!, user.FullName, userContext.Name, group.Id, group.Name), cancellationToken);

            Group updated = await groupRepository.FindWithMembersAsync(group.Id, cancellationToken) ?? group;
            return GroupResponse.From(updated, userContext.Id);
        }
    }
}
