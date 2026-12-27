using Manji.Domain.Entities.Gallery;
using Manji.Domain.Entities.Identity;

namespace Manji.Application.UseCases.Gallery
{
    /// <summary>
    /// Coleção da galeria.
    /// </summary>
    /// <param name="Id">ID da coleção.</param>
    /// <param name="Name">Nome da coleção.</param>
    /// <param name="Description">Descrição da coleção. Vazio quando não foi informada.</param>
    /// <param name="CreatedAt">Data e hora (UTC) em que a coleção foi criada.</param>
    /// <param name="CreatedBy">Usuário que criou a coleção.</param>
    /// <param name="Group">Grupo da coleção. Vazio para coleções criadas antes dos grupos, que ainda não foram associadas.</param>
    /// <param name="Memories">Memórias da coleção.</param>
    public sealed record CollectionResponse(
        Guid Id,
        string Name,
        string? Description,
        DateTimeOffset CreatedAt,
        CollectionResponse.CreatedByResponse CreatedBy,
        CollectionResponse.GroupResponse? Group,
        IReadOnlyList<MemoryResponse> Memories
    )
    {
        /// <summary>
        /// Usuário que criou a coleção.
        /// </summary>
        /// <param name="Id">ID do usuário.</param>
        /// <param name="Name">Nome do usuário.</param>
        public sealed record CreatedByResponse(Guid Id, string Name);

        /// <summary>
        /// Grupo da coleção.
        /// </summary>
        /// <param name="Id">ID do grupo.</param>
        /// <param name="Name">Nome do grupo.</param>
        public sealed record GroupResponse(Guid Id, string Name);

        public static CollectionResponse From(Collection collection)
        {
            if (collection.CreatedBy is not User createdBy)
                throw new ArgumentException("O usuário precisa estar carregado.", nameof(collection));

            if (collection.HasGroup && collection.Group is null)
                throw new ArgumentException("O grupo precisa estar carregado.", nameof(collection));

            return new CollectionResponse(
                Id: collection.Id,
                Name: collection.Name,
                Description: collection.Description,
                CreatedAt: collection.CreatedAt,
                CreatedBy: new(Id: createdBy.Id, Name: createdBy.FullName),
                Group: collection.Group is Group group ? new(Id: group.Id, Name: group.Name) : null,
                Memories: [.. collection.Memories.Select(memory => MemoryResponse.From(memory, memory.Track))]
            );
        }
    }
}