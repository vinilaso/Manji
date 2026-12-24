using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Errors.Gallery;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Gallery.CreateCollection
{
    internal sealed class CreateCollectionHandler(
        ICollectionRepository collectionRepository, 
        IUserContext userContext, 
        IUnitOfWork uow,
        TimeProvider timeProvider) : IRequestHandler<CreateCollectionCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(CreateCollectionCommand request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated)
                return UserErrors.AuthenticationRequired;

            if (await collectionRepository.ExistsByNameAsync(request.Name, cancellationToken))
                return CollectionErrors.DuplicateName;

            Result<Collection> create = Collection.Create(request.Name, request.Description, userContext.Id, timeProvider.GetUtcNow());

            if (create.IsFailure)
                return create.Error;

            await collectionRepository.AddAsync(create.Value, cancellationToken);
            await uow.CommitChangesAsync(cancellationToken);

            return create.Value.Id;
        }
    }
}
