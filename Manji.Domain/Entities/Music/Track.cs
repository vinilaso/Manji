using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Music;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Entities.Music
{
    public sealed class Track : IDomainEntity
    {
        public Guid Id { get; private set; }

        public string Title { get; private set; } = string.Empty;
        public string? ExternalId { get; private set; }
        public string? Url { get; private set; }
        public int? DurationInSeconds { get; private set; }
        public string? PreviewUrl { get; private set; }

        public Guid ArtistId { get; private set; }
        public Artist? Artist { get; private set; }

        public Guid? AlbumId { get; private set; }
        public Album? Album { get; private set; }

        public Guid? CreatedByUserId { get; private set; }
        public User? CreatedBy { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }
        public ResourceOrigin Origin { get; private set; } = ResourceOrigin.None;

        public bool IsManual => Origin is ResourceOrigin.Manual;

        private Track()
        {
        }

        public static Result<Track> CreateFromCatalog(
            string externalId,
            string title,
            string url,
            int durationInSeconds,
            string? previewUrl,
            Guid artistId,
            Guid? albumId,
            DateTimeOffset now)
        {
            if (string.IsNullOrWhiteSpace(externalId))
                return TrackErrors.ExternalIdRequired;

            Result validation = ValidateCatalogData(title, url, durationInSeconds);

            if (validation.IsFailure)
                return validation.Error;

            if (artistId == Guid.Empty)
                return TrackErrors.ArtistRequired;

            return new Track
            {
                Id = Guid.NewGuid(),
                ExternalId = externalId.Trim(),
                Title = title.Trim(),
                Url = url.Trim(),
                DurationInSeconds = durationInSeconds,
                PreviewUrl = NormalizeOptional(previewUrl),
                ArtistId = artistId,
                AlbumId = albumId,
                CreatedAt = now,
                Origin = ResourceOrigin.Catalog
            };
        }

        public static Result<Track> CreateManual(
            string title,
            Guid artistId,
            Guid? albumId,
            int? durationInSeconds,
            Guid createdByUserId,
            DateTimeOffset now)
        {
            if (string.IsNullOrWhiteSpace(title))
                return TrackErrors.TitleRequired;

            if (artistId == Guid.Empty)
                return TrackErrors.ArtistRequired;

            if (durationInSeconds is < 0)
                return TrackErrors.InvalidDuration;

            return new Track
            {
                Id = Guid.NewGuid(),
                Title = title.Trim(),
                DurationInSeconds = durationInSeconds,
                ArtistId = artistId,
                AlbumId = albumId,
                CreatedByUserId = createdByUserId,
                CreatedAt = now,
                Origin = ResourceOrigin.Manual
            };
        }

        public Result Refresh(string title, string url, int durationInSeconds, string? previewUrl)
        {
            if (IsManual)
                return TrackErrors.NotFromCatalog;

            Result validation = ValidateCatalogData(title, url, durationInSeconds);

            if (validation.IsFailure)
                return validation.Error;

            Title = title.Trim();
            Url = url.Trim();
            DurationInSeconds = durationInSeconds;
            PreviewUrl = NormalizeOptional(previewUrl);

            return Result.Success();
        }

        public Result LinkToCatalog(string externalId, string url, int durationInSeconds, string? previewUrl)
        {
            if (!IsManual)
                return TrackErrors.AlreadyFromCatalog;

            if (string.IsNullOrWhiteSpace(externalId))
                return TrackErrors.ExternalIdRequired;

            Result validation = ValidateCatalogData(Title, url, durationInSeconds);

            if (validation.IsFailure)
                return validation.Error;

            ExternalId = externalId.Trim();
            Url = url.Trim();
            DurationInSeconds = durationInSeconds;
            PreviewUrl = NormalizeOptional(previewUrl);
            Origin = ResourceOrigin.Catalog;

            return Result.Success();
        }

        private static Result ValidateCatalogData(string title, string url, int durationInSeconds)
        {
            if (string.IsNullOrWhiteSpace(title))
                return TrackErrors.TitleRequired;

            if (string.IsNullOrWhiteSpace(url))
                return TrackErrors.UrlRequired;

            if (durationInSeconds < 0)
                return TrackErrors.InvalidDuration;

            return Result.Success();
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
