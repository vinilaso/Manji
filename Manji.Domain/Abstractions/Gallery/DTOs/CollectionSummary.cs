namespace Manji.Domain.Abstractions.Gallery.DTOs
{
    public sealed class CollectionSummary
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public string CreatedBy { get; init; } = string.Empty;
        public DateTimeOffset CreatedAt { get; init; }
        public Guid? GroupId { get; init; }
        public string? GroupName { get; init; }
        public int MemoryCount { get; init; }

        /// <summary>
        /// IDs dos arquivos das fotos mais recentes da coleção, para as miniaturas.
        /// </summary>
        public IReadOnlyList<Guid> ThumbnailFileIds { get; init; } = [];
    }
}
