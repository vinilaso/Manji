namespace Manji.Application.UseCases.Gallery.SearchCollections
{
    /// <summary>
    /// Coleção na lista da galeria, com as miniaturas das fotos mais recentes.
    /// </summary>
    /// <param name="Id">ID da coleção.</param>
    /// <param name="Name">Nome da coleção.</param>
    /// <param name="Description">Descrição da coleção. Vazio quando não foi informada.</param>
    /// <param name="CreatedBy">Nome do usuário que criou a coleção.</param>
    /// <param name="CreatedAt">Data e hora (UTC) em que a coleção foi criada.</param>
    /// <param name="MemoryCount">Quantidade de memórias (fotos e vídeos) na coleção.</param>
    /// <param name="ThumbnailLinks">Endereços das até 4 fotos mais recentes da coleção. Vazio quando a coleção ainda não tem fotos.</param>
    public sealed record CollectionThumbnailResponse(
        Guid Id,
        string Name,
        string? Description,
        string CreatedBy,
        DateTimeOffset CreatedAt,
        int MemoryCount,
        IReadOnlyList<string> ThumbnailLinks
    );
}
