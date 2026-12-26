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

        public IReadOnlyCollection<Memory> Memories => _memories.AsReadOnly();

        private Collection()
        {
        }

        public static Result<Collection> Create(string name, string? description, Guid createdById, DateTimeOffset now)
        {
            if (string.IsNullOrWhiteSpace(name))
                return CollectionErrors.NameRequired;

            return new Collection
            {
                Id = Guid.NewGuid(),
                Name = name.Trim(),
                Description = description?.Trim(),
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
    }
}
