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
        IUnitOfWork uow) : IRequestHandler<UpdateCollectionCommand, Result<CollectionResponse>>
    {
        public async Task<Result<CollectionResponse>> Handle(UpdateCollectionCommand request, CancellationToken cancellationToken)
        {
            if (await collectionRepository.FindAndIncludeUserAsync(request.CollectionId, cancellationToken) is not Collection collection)
                return CollectionErrors.NotFound;

            Result update = collection.Update(request.Name, request.Description);

            if (update.IsFailure)
                return update.Error;

            await uow.CommitChangesAsync(cancellationToken);

            return CollectionResponse.From(collection);
        }
    }
}
