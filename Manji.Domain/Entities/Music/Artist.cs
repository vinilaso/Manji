using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Music
{
    public sealed class Artist : IDomainEntity
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? ExternalId { get; private set; }
        public string? PictureUrl { get; private set; }

        public Guid? CreatedByUserId { get; private set; }
        public User? CreatedBy { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }
        public ResourceOrigin Origin { get; private set; } = ResourceOrigin.None;

        public bool IsManual => Origin is ResourceOrigin.Manual;

        private Artist()
        {
        }

        public static Result<Artist> CreateFromCatalog(string externalId, string name, string? pictureUrl, DateTimeOffset now)
        {
            if (string.IsNullOrWhiteSpace(externalId))
                return ArtistErrors.ExternalIdRequired;

            if (string.IsNullOrWhiteSpace(name))
                return ArtistErrors.NameRequired;

            return new Artist
            {
                Id = Guid.NewGuid(),
                ExternalId = externalId,
                Name = name.Trim(),
                PictureUrl = pictureUrl,
                CreatedAt = now,
                Origin = ResourceOrigin.Catalog
            };
        }

        public static Result<Artist> CreateManual(string name, Guid createdByUserId, DateTimeOffset now)
        {
            if (string.IsNullOrWhiteSpace(name))
                return ArtistErrors.NameRequired;

            return new Artist
            {
                Id = Guid.NewGuid(),
                Name = name.Trim(),
                CreatedByUserId = createdByUserId,
                CreatedAt = now,
                Origin = ResourceOrigin.Manual
            };
        }

        public Result Refresh(string name, string? pictureUrl)
        {
            if (IsManual)
                return ArtistErrors.NotFromCatalog;

            if (string.IsNullOrWhiteSpace(name))
                return ArtistErrors.NameRequired;

            Name = name.Trim();
            PictureUrl = pictureUrl;

            return Result.Success();
        }

        public Result LinkToCatalog(string externalId, string? pictureUrl)
        {
            if (!IsManual)
                return ArtistErrors.AlreadyFromCatalog;

            if (string.IsNullOrWhiteSpace(externalId))
                return ArtistErrors.ExternalIdRequired;

            ExternalId = externalId.Trim();
            PictureUrl = pictureUrl;
            Origin = ResourceOrigin.Catalog;

            return Result.Success();
        }
    }
}
