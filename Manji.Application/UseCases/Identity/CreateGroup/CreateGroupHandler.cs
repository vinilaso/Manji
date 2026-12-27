using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.CreateGroup
{
    internal sealed class CreateGroupHandler(
        IUserContext userContext,
        IGroupRepository groupRepository,
        IUnitOfWork uow,
        TimeProvider timeProvider) : IRequestHandler<CreateGroupCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
        {
            Result<Group> group = Group.Create(request.Name, request.Description, userContext.Id, timeProvider.GetUtcNow());

            if (group.IsFailure)
                return group.Error;

            await groupRepository.AddAsync(group.Value, cancellationToken);
            await uow.CommitChangesAsync(cancellationToken);

            return group.Value.Id;
        }
    }
}
