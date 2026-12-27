using Manji.Application.Services.Gallery;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Errors.Gallery;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Gallery.ChangeCollectionGroup
{
    internal sealed class ChangeCollectionGroupHandler(
        ICollectionRepository collectionRepository,
        ICollectionAccess collectionAccess,
        IUnitOfWork uow) : IRequestHandler<ChangeCollectionGroupCommand, Result<CollectionResponse>>
    {
        public async Task<Result<CollectionResponse>> Handle(ChangeCollectionGroupCommand request, CancellationToken cancellationToken)
        {
            if (await collectionRepository.FindByIdAsync(request.CollectionId, cancellationToken) is not Collection collection
                || !await collectionAccess.CanViewAsync(collection, cancellationToken))
                return CollectionErrors.NotFound;

            if (!await collectionAccess.CanChangeGroupAsync(collection, cancellationToken))
                return CollectionErrors.GroupChangeNotAllowed;

            if (!await collectionAccess.IsMemberAsync(request.GroupId, cancellationToken))
                return GroupErrors.NotFound;

            if (await collectionRepository.ExistsByNameAsync(request.GroupId, collection.Name, exceptId: collection.Id, cancellationToken))
                return CollectionErrors.DuplicateName;

            Result change = collection.HasGroup
                ? collection.MoveToGroup(request.GroupId)
                : collection.AssignToGroup(request.GroupId);

            if (change.IsFailure)
                return change.Error;

            await uow.CommitChangesAsync(cancellationToken);

            if (await collectionRepository.FindAndIncludeUserAsync(collection.Id, cancellationToken) is not Collection updated)
                return CollectionErrors.NotFound;

            return CollectionResponse.From(updated);
        }
    }
}
