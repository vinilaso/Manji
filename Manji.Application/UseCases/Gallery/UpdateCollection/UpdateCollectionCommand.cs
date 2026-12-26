using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Gallery.UpdateCollection
{
    public sealed record UpdateCollectionCommand(Guid CollectionId, string Name, string? Description) : ICommand<Result<CollectionResponse>>, ILoggedUserScopedRequest;
}
