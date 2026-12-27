using Manji.Application.Services.Gallery;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Errors.Gallery;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Gallery.UpdateCollection
{
    internal sealed class UpdateCollectionHandler(
        ICollectionRepository collectionRepository,
        ICollectionAccess collectionAccess,
        IUnitOfWork uow) : IRequestHandler<UpdateCollectionCommand, Result<CollectionResponse>>
    {
        public async Task<Result<CollectionResponse>> Handle(UpdateCollectionCommand request, CancellationToken cancellationToken)
        {
            if (await collectionRepository.FindAndIncludeUserAsync(request.CollectionId, cancellationToken) is not Collection collection)
                return CollectionErrors.NotFound;

            if (!await collectionAccess.CanViewAsync(collection, cancellationToken))
                return CollectionErrors.NotFound;

            if (!await collectionAccess.CanEditAsync(collection, cancellationToken))
                return CollectionErrors.EditNotAllowed;

            if (!string.IsNullOrWhiteSpace(request.Name)
                && await collectionRepository.ExistsByNameAsync(collection.GroupId, request.Name.Trim(), exceptId: collection.Id, cancellationToken))
                return CollectionErrors.DuplicateName;

            Result update = collection.Update(request.Name, request.Description);

            if (update.IsFailure)
                return update.Error;

            await uow.CommitChangesAsync(cancellationToken);

            return CollectionResponse.From(collection);
        }
    }
}