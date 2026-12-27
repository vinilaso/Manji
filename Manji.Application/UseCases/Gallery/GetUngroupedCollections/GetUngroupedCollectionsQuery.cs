using Manji.Application.Messaging;
using Manji.Application.UseCases.Gallery.SearchCollections;
using Manji.Domain.Patterns.Results;

namespace Manji.Application.UseCases.Gallery.GetUngroupedCollections
{
    /// <summary>
    /// Coleções criadas antes dos grupos que ainda não foram associadas: as do usuário ou, para o admin, todas.
    /// </summary>
    public sealed record GetUngroupedCollectionsQuery
        : IQuery<Result<IReadOnlyList<CollectionThumbnailResponse>>>, ILoggedUserScopedRequest;
}
