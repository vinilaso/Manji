using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Identity
{
    public sealed class Group : IDomainEntity
    {
        public const int MaxNameLength = 100;
        public const int MaxDescriptionLength = 1000;

        private readonly List<GroupMember> _members = [];

        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        public Guid CreatedById { get; private set; }
        public User? CreatedBy { get; private set; }

        public IReadOnlyList<GroupMember> Members => _members.AsReadOnly();

        private Group()
        {
        }

        public static Result<Group> Create(string name, string? description, Guid ownerId, DateTimeOffset now)
        {
            Result<(string Name, string? Description)> details = NormalizeDetails(name, description);

            if (details.IsFailure)
                return details.Error;

            Group group = new()
            {
                Id = Guid.NewGuid(),
                Name = details.Value.Name,
                Description = details.Value.Description,
                CreatedById = ownerId,
                CreatedAt = now
            };

            group._members.Add(GroupMember.Create(group.Id, ownerId, GroupRole.Owner, now));

            return group;
        }

        public Result Update(Guid actorId, string name, string? description)
        {
            if (!IsOwner(actorId))
                return GroupErrors.OwnerRequired;

            Result<(string Name, string? Description)> details = NormalizeDetails(name, description);

            if (details.IsFailure)
                return details.Error;

            Name = details.Value.Name;
            Description = details.Value.Description;

            return Result.Success();
        }

        public Result AddMember(Guid actorId, Guid userId, DateTimeOffset now)
        {
            if (!IsOwner(actorId))
                return GroupErrors.OwnerRequired;

            if (IsMember(userId))
                return GroupErrors.AlreadyMember;

            _members.Add(GroupMember.Create(Id, userId, GroupRole.Member, now));

            return Result.Success();
        }

        public Result RemoveMember(Guid actorId, Guid userId)
        {
            if (FindMember(userId) is not GroupMember member)
                return GroupErrors.MemberNotFound;

            if (actorId != userId && !IsOwner(actorId))
                return GroupErrors.OwnerRequired;

            if (member.Role.IsOwner && CountOwners() == 1)
                return GroupErrors.LastOwner;

            _members.Remove(member);

            return Result.Success();
        }

        public Result ChangeRole(Guid actorId, Guid userId, GroupRole role)
        {
            if (!IsOwner(actorId))
                return GroupErrors.OwnerRequired;

            if (FindMember(userId) is not GroupMember member)
                return GroupErrors.MemberNotFound;

            if (member.Role.IsOwner && !role.IsOwner && CountOwners() == 1)
                return GroupErrors.LastOwner;

            member.ChangeRole(role);

            return Result.Success();
        }

        public bool IsMember(Guid userId) => FindMember(userId) is not null;
        public bool IsOwner(Guid userId) => FindMember(userId)?.Role.IsOwner ?? false;

        private GroupMember? FindMember(Guid userId)
        {
            return _members.FirstOrDefault(member => member.UserId == userId);
        }

        private int CountOwners()
        {
            return _members.Count(member => member.Role.IsOwner);
        }

        private static Result<(string Name, string? Description)> NormalizeDetails(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                return GroupErrors.NameRequired;

            string cleanName = name.Trim();

            if (cleanName.Length > MaxNameLength)
                return GroupErrors.NameTooLong;

            string? cleanDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();

            if (cleanDescription?.Length > MaxDescriptionLength)
                return GroupErrors.DescriptionTooLong;

            return (cleanName, cleanDescription);
        }
    }
}
