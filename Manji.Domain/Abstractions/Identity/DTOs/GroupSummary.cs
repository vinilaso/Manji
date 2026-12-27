using Manji.Domain.Entities.Identity;

namespace Manji.Domain.Abstractions.Identity.DTOs
{
    public sealed class GroupSummary
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public GroupRole Role { get; init; }
        public int MemberCount { get; init; }
        public int CollectionCount { get; init; }
    }
}
