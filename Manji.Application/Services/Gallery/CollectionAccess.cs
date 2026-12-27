using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Entities.Identity;

namespace Manji.Application.Services.Gallery
{
    internal sealed class CollectionAccess(IUserContext userContext, IGroupRepository groupRepository) : ICollectionAccess
    {
        private readonly Dictionary<Guid, GroupRole?> roles = [];

        public CollectionViewer Viewer => new(userContext.Id, userContext.Role.IsAdmin);

        public async Task<bool> CanChangeGroupAsync(Collection collection, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(collection);

            if (collection.GroupId is not Guid groupId)
                return IsCreatorOrAdmin(collection.CreatedById);

            GroupRole? role = await FindRoleAsync(groupId, cancellationToken);

            if (role is null)
                return false;

            return role.Value.IsOwner || collection.CreatedById == userContext.Id;
        }

        public Task<bool> CanEditAsync(Collection collection, CancellationToken cancellationToken = default)
        {
            return CanViewAsync(collection, cancellationToken);
        }

        public Task<bool> CanViewAsync(Collection collection, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(collection);
            return CanViewAsync(collection.GroupId, collection.CreatedById, cancellationToken);
        }

        public async Task<bool> CanViewAsync(Guid? groupId, Guid createdById, CancellationToken cancellationToken = default)
        {
            if (groupId is Guid id)
                return await FindRoleAsync(id, cancellationToken) is not null;

            return IsCreatorOrAdmin(createdById);
        }

        public async Task<bool> IsMemberAsync(Guid groupId, CancellationToken cancellationToken = default)
        {
            return await FindRoleAsync(groupId, cancellationToken) is not null;
        }

        private bool IsCreatorOrAdmin(Guid createdById)
        {
            return createdById == userContext.Id || userContext.Role.IsAdmin;
        }

        private async Task<GroupRole?> FindRoleAsync(Guid groupId, CancellationToken cancellationToken)
        {
            if (roles.TryGetValue(groupId, out GroupRole? role))
                return role;

            role = await groupRepository.FindRoleAsync(groupId, userContext.Id, cancellationToken);
            roles[groupId] = role;

            return role;
        }
    }
}
