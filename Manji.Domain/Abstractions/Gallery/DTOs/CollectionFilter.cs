using Manji.Domain.Abstractions.Pagination;

namespace Manji.Domain.Abstractions.Gallery.DTOs
{
    public sealed record CollectionFilter
    {
        public string? Text { get; init; }
        public Guid? GroupId { get; init; }
        public DateOnly? From { get; init; }
        public DateOnly? To { get; init; }
        public SortDirection Order { get; init; }

        public bool IsEmpty => string.IsNullOrWhiteSpace(Text) && !GroupId.HasValue && !From.HasValue && !To.HasValue;
    }
}
