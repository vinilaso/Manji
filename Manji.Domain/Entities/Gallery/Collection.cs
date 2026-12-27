using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Gallery;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Gallery
{
    public sealed class Collection : IDomainEntity
    {
        private readonly List<Memory> _memories = [];

        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        
        public Guid CreatedById { get; private set; }
        public User? CreatedBy { get; private set; }

        public Guid? GroupId { get; private set; }
        public Group? Group { get; private set; }

        public IReadOnlyCollection<Memory> Memories => _memories.AsReadOnly();
        public bool HasGroup => GroupId.HasValue;

        private Collection()
        {
        }

        public static Result<Collection> Create(string name, string? description, Guid groupId, Guid createdById, DateTimeOffset now)
        {
            if (string.IsNullOrWhiteSpace(name))
                return CollectionErrors.NameRequired;

            return new Collection
            {
                Id = Guid.NewGuid(),
                Name = name.Trim(),
                Description = description?.Trim(),
                GroupId = groupId,
                CreatedById = createdById,
                CreatedAt = now
            };
        }

        public Result Update(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                return CollectionErrors.NameRequired;

            Name = name.Trim();
            Description = description?.Trim();

            return Result.Success();
        }

        public Result AssignToGroup(Guid groupId)
        {
            if (HasGroup)
                return CollectionErrors.AlreadyInGroup;

            GroupId = groupId;
            return Result.Success();
        }

        public Result MoveToGroup(Guid groupId)
        {
            if (!HasGroup)
                return CollectionErrors.NotInGroup;

            if (GroupId == groupId)
                return CollectionErrors.SameGroup;

            GroupId = groupId;
            return Result.Success();
        }
    }
}
