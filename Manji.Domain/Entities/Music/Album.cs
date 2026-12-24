using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Music
{
    public sealed class Album : IDomainEntity
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string? ExternalId { get; private set; }
        public string? PictureUrl { get; private set; }

        public Guid? CreatedByUserId { get; private set; }
        public User? CreatedBy { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }
        public ResourceOrigin Origin { get; private set; } = ResourceOrigin.None;

        public bool IsManual => Origin is ResourceOrigin.Manual;

        public static Result<Album> CreateFromCatalog(string externalId, string title, string? pictureUrl, DateTimeOffset now)
        {
            if (string.IsNullOrWhiteSpace(externalId))
                return AlbumErrors.ExternalIdRequired;

            if (string.IsNullOrWhiteSpace(title))
                return AlbumErrors.TitleRequired;

            return new Album
            {
                Id = Guid.NewGuid(),
                ExternalId = externalId,
                Title = title.Trim(),
                PictureUrl = pictureUrl,
                CreatedAt = now,
                Origin = ResourceOrigin.Catalog
            };
        }

        public static Result<Album> CreateManual(string title, Guid createdByUserId, DateTimeOffset now)
        {
            if (string.IsNullOrWhiteSpace(title))
                return AlbumErrors.TitleRequired;

            return new Album
            {
                Id = Guid.NewGuid(),
                Title = title.Trim(),
                CreatedByUserId = createdByUserId,
                CreatedAt = now,
                Origin = ResourceOrigin.Manual
            };
        }

        public Result Refresh(string title, string? pictureUrl)
        {
            if (IsManual)
                return AlbumErrors.NotFromCatalog;

            if (string.IsNullOrWhiteSpace(title))
                return AlbumErrors.TitleRequired;

            Title = title.Trim();
            PictureUrl = pictureUrl;

            return Result.Success();
        }
    }
}
