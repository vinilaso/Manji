using Manji.Domain.Abstractions.Identity.DTOs;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Identity
{
    internal sealed class GroupRepository(ManjiContext context) : AbstractRepository<Group>(context), IGroupRepository
    {
        public async Task<IReadOnlyList<GroupSummary>> FindByMemberAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await Set
                .Where(group => group.Members.Any(member => member.UserId == userId))
                .OrderBy(group => group.Name)
                .Select(group => new GroupSummary
                {
                    Id = group.Id,
                    Name = group.Name,
                    Description = group.Description,
                    Role = group.Members
                        .Where(member => member.UserId == userId)
                        .Select(member => member.Role)
                        .First(),
                    MemberCount = group.Members.Count(),
                    CollectionCount = Context.Set<Collection>().Count(collection => collection.GroupId == group.Id)
                })
                .ToListAsync(cancellationToken);
        }

        public Task<GroupRole?> FindRoleAsync(Guid groupId, Guid userId, CancellationToken cancellationToken = default)
        {
            return Context.Set<GroupMember>()
                .Where(member => member.GroupId == groupId && member.UserId == userId)
                .Select(member => (GroupRole?)member.Role)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<Group?> FindWithMembersAsync(Guid groupId, CancellationToken cancellationToken = default)
        {
            return Set
                .Where(group => group.Id == groupId)
                .Include(group => group.Members)
                    .ThenInclude(member => member.User)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<bool> HasCollectionsAsync(Guid groupId, CancellationToken cancellationToken = default)
        {
            return Context.Set<Collection>().AnyAsync(collection => collection.GroupId == groupId, cancellationToken);
        }
    }
}
