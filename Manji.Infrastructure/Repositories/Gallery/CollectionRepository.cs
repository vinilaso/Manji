using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Abstractions.Pagination;
using Manji.Domain.Date;
using Manji.Domain.Entities.Files;
using Manji.Domain.Entities.Gallery;
using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Database;
using Manji.Infrastructure.Extensions.System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Repositories.Gallery
{
    internal sealed class CollectionRepository(ManjiContext context) : AbstractRepository<Collection>(context), ICollectionRepository
    {
        private const int ThumbnailCount = 4;

        public Task<bool> ExistsByNameAsync(Guid? groupId, string name, Guid? exceptId = null, CancellationToken cancellationToken = default)
        {
            return Set.AnyAsync(collection =>
                collection.GroupId == groupId
                && collection.Name == name
                && (exceptId == null || collection.Id != exceptId),
                cancellationToken);
        }

        public Task<Collection?> FindAndIncludeUserAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Set
                .Where(collection => collection.Id == id)
                .Include(collection => collection.CreatedBy)
                .Include(collection => collection.Group)
                .Include(collection => collection.Memories)
                    .ThenInclude(memory => memory.File)
                .Include(collection => collection.Memories)
                    .ThenInclude(memory => memory.Track)
                        .ThenInclude(track => track!.Artist)
                .Include(collection => collection.Memories)
                    .ThenInclude(memory => memory.Track)
                        .ThenInclude(track => track!.Album)
                .AsSplitQuery()
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<CollectionSummary>> FindUngroupedAsync(CollectionViewer viewer, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(viewer);

            IQueryable<Collection> ungrouped = VisibleTo(viewer).Where(collection => collection.GroupId == null);

            return await ToSummaries(ungrouped)
                .OrderByDescending(collection => collection.CreatedAt)
                .ThenByDescending(collection => collection.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<PagedResult<CollectionSummary>> SearchAsync(CollectionFilter filter, PageRequest page, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(filter);
            ArgumentNullException.ThrowIfNull(page);

            IQueryable<Collection> filtered = Set;

            if (!string.IsNullOrWhiteSpace(filter.Text))
            {
                string text = filter.Text.Trim();
                filtered = filtered.Where(collection => collection.Name.Contains(text) || (collection.Description != null && collection.Description.Contains(text)));
            }

            if (filter.From.HasValue)
            {
                DateTimeOffset start = AppCalendar.StartOfDay(filter.From.Value);
                filtered = filtered.Where(collection => collection.CreatedAt >= start);
            }

            if (filter.To.HasValue)
            {
                DateTimeOffset end = AppCalendar.StartOfDay(filter.To.Value.AddDays(1));
                filtered = filtered.Where(collection => collection.CreatedAt < end);
            }

            IQueryable<CollectionSummary> query = filtered
                .Select(collection => new CollectionSummary
                {
                    Id = collection.Id,
                    Name = collection.Name,
                    Description = collection.Description,
                    CreatedAt = collection.CreatedAt,

                    CreatedBy = Context.Set<User>()
                        .Where(user => user.Id == collection.CreatedById)
                        .Select(user => user.FullName)
                        .FirstOrDefault() ?? string.Empty,

                    MemoryCount = Context.Set<Memory>()
                        .Count(memory => memory.CollectionId == collection.Id),

                    ThumbnailFileIds = Context.Set<Memory>()
                        .Where(memory => memory.CollectionId == collection.Id && memory.File!.Kind == FileKind.Photo)
                        .OrderByDescending(memory => memory.CreatedAt)
                        .Select(memory => memory.FileId)
                        .Take(ThumbnailCount)
                        .ToList()
                });

            IOrderedQueryable<CollectionSummary> ordered = filter.Order is SortDirection.Ascending
                ? query.OrderBy(collection => collection.CreatedAt).ThenBy(collection => collection.Id)
                : query.OrderByDescending(collection => collection.CreatedAt).ThenByDescending(collection => collection.Id);

            return ordered.ToPagedResult(page, cancellationToken);
        }

        public Task<PagedResult<CollectionSummary>> SearchAsync(CollectionFilter filter, CollectionViewer viewer, PageRequest page, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(filter);
            ArgumentNullException.ThrowIfNull(viewer);
            ArgumentNullException.ThrowIfNull(page);

            IQueryable<Collection> filtered = VisibleTo(viewer);

            if (filter.GroupId.HasValue)
            {
                Guid groupId = filter.GroupId.Value;
                filtered = filtered.Where(collection => collection.GroupId == groupId);
            }

            if (!string.IsNullOrWhiteSpace(filter.Text))
            {
                string text = filter.Text.Trim();
                filtered = filtered.Where(collection => collection.Name.Contains(text) || (collection.Description != null && collection.Description.Contains(text)));
            }

            if (filter.From.HasValue)
            {
                DateTimeOffset start = AppCalendar.StartOfDay(filter.From.Value);
                filtered = filtered.Where(collection => collection.CreatedAt >= start);
            }

            if (filter.To.HasValue)
            {
                DateTimeOffset end = AppCalendar.StartOfDay(filter.To.Value.AddDays(1));
                filtered = filtered.Where(collection => collection.CreatedAt < end);
            }

            IQueryable<CollectionSummary> query = ToSummaries(filtered);

            IOrderedQueryable<CollectionSummary> ordered = filter.Order is SortDirection.Ascending
                ? query.OrderBy(collection => collection.CreatedAt).ThenBy(collection => collection.Id)
                : query.OrderByDescending(collection => collection.CreatedAt).ThenByDescending(collection => collection.Id);

            return ordered.ToPagedResult(page, cancellationToken);
        }

        private IQueryable<Collection> VisibleTo(CollectionViewer viewer)
        {
            Guid userId = viewer.UserId;
            bool isAdmin = viewer.IsAdmin;

            IQueryable<Guid> groupIds = Context.Set<GroupMember>()
                .Where(member => member.UserId == userId)
                .Select(member => member.GroupId);

            return Set.Where(collection =>
                (collection.GroupId != null && groupIds.Contains(collection.GroupId.Value))
                || (collection.GroupId == null && (isAdmin || collection.CreatedById == userId)));
        }

        private IQueryable<CollectionSummary> ToSummaries(IQueryable<Collection> collections)
        {
            return collections.Select(collection => new CollectionSummary
            {
                Id = collection.Id,
                Name = collection.Name,
                Description = collection.Description,
                CreatedAt = collection.CreatedAt,
                GroupId = collection.GroupId,

                GroupName = Context.Set<Group>()
                    .Where(group => group.Id == collection.GroupId)
                    .Select(group => group.Name)
                    .FirstOrDefault(),

                CreatedBy = Context.Set<User>()
                    .Where(user => user.Id == collection.CreatedById)
                    .Select(user => user.FullName)
                    .FirstOrDefault() ?? string.Empty,

                MemoryCount = Context.Set<Memory>()
                    .Count(memory => memory.CollectionId == collection.Id),

                ThumbnailFileIds = Context.Set<Memory>()
                    .Where(memory => memory.CollectionId == collection.Id && memory.File!.Kind == FileKind.Photo)
                    .OrderByDescending(memory => memory.CreatedAt)
                    .Select(memory => memory.FileId)
                    .Take(ThumbnailCount)
                    .ToList()
            });
        }
    }
}
