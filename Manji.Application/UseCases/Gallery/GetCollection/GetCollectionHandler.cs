using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Errors.Gallery;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Gallery.GetCollection
{
    internal sealed class GetCollectionHandler(ICollectionRepository collectionRepository, IUserContext userContext) : IRequestHandler<GetCollectionQuery, Result<CollectionResponse>>
    {
        public async Task<Result<CollectionResponse>> Handle(GetCollectionQuery request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated)
                return UserErrors.AuthenticationRequired;

            if (await collectionRepository.FindAndIncludeUserAsync(request.CollectionId, cancellationToken) is not Collection collection)
                return CollectionErrors.NotFound;

            return CollectionResponse.From(collection);
        }
    }
}
