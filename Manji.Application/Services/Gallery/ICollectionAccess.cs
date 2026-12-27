using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Entities.Gallery;

namespace Manji.Application.Services.Gallery
{
    internal interface ICollectionAccess
    {
        CollectionViewer Viewer { get; }

        Task<bool> CanViewAsync(Collection collection, CancellationToken cancellationToken = default);
        Task<bool> CanViewAsync(Guid? groupId, Guid createdById, CancellationToken cancellationToken = default);
        Task<bool> CanEditAsync(Collection collection, CancellationToken cancellationToken = default);
        Task<bool> CanChangeGroupAsync(Collection collection, CancellationToken cancellationToken = default);
        Task<bool> IsMemberAsync(Guid groupId, CancellationToken cancellationToken = default);
    }
}
