using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.UpdateGroup
{
    internal sealed class UpdateGroupHandler(
        IUserContext userContext,
        IGroupRepository groupRepository,
        IUnitOfWork uow) : IRequestHandler<UpdateGroupCommand, Result<GroupResponse>>
    {
        public async Task<Result<GroupResponse>> Handle(UpdateGroupCommand request, CancellationToken cancellationToken)
        {
            if (await groupRepository.FindWithMembersAsync(request.GroupId, cancellationToken) is not Group group
                || !group.IsMember(userContext.Id))
                return GroupErrors.NotFound;

            Result update = group.Update(userContext.Id, request.Name, request.Description);

            if (update.IsFailure)
                return update.Error;

            await uow.CommitChangesAsync(cancellationToken);

            return GroupResponse.From(group, userContext.Id);
        }
    }
}
