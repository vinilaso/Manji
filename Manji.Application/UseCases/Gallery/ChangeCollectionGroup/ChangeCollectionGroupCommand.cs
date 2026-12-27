using Manji.Application.Messaging;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Gallery.ChangeCollectionGroup
{
    /// <summary>
    /// Associa ao grupo uma coleção sem grupo, ou move a coleção do grupo atual para outro.
    /// </summary>
    public sealed record ChangeCollectionGroupCommand(Guid CollectionId, Guid GroupId)
        : ICommand<Result<CollectionResponse>>, ILoggedUserScopedRequest;
}
