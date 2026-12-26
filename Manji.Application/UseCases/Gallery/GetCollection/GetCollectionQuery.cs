using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Gallery.GetCollection
{
    public sealed record GetCollectionQuery(Guid CollectionId) : IQuery<Result<CollectionResponse>>, ILoggedUserScopedRequest;
}
