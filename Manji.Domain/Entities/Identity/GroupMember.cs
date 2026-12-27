namespace Manji.Domain.Entities.Identity
{
    public sealed class GroupMember
    {
        public Guid GroupId { get; private set; }

        public Guid UserId { get; private set; }
        public User? User { get; private set; }

        public GroupRole Role { get; private set; }
        public DateTimeOffset JoinedAt { get; private set; }

        private GroupMember()
        {
        }

        internal static GroupMember Create(Guid groupId, Guid userId, GroupRole role, DateTimeOffset now)
        {
            return new GroupMember
            {
                GroupId = groupId,
                UserId = userId,
                Role = role,
                JoinedAt = now
            };
        }

        internal void ChangeRole(GroupRole role)
        {
            Role = role;
        }
    }
}
