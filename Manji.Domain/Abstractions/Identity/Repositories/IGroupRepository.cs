using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Identity.DTOs;
using Manji.Domain.Entities.Identity;

namespace Manji.Domain.Abstractions.Identity.Repositories
{
    public interface IGroupRepository : IRepository<Group>
    {
        Task<Group?> FindWithMembersAsync(Guid groupId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<GroupSummary>> FindByMemberAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<GroupRole?> FindRoleAsync(Guid groupId, Guid userId, CancellationToken cancellationToken = default);
        Task<bool> HasCollectionsAsync(Guid groupId, CancellationToken cancellationToken = default);
    }
}
